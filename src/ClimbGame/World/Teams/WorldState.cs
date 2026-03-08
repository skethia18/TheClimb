namespace ClimbGame.World;

/// <summary>
/// The complete live state of the football world.
/// Created once at career start by WorldBuilder.
/// Persisted in the save file. Mutated each week by WorldSim.
/// </summary>
public class WorldState
{
    // ── All teams ─────────────────────────────────────────────────────────────

    public List<CollegeTeam> CollegeTeams   { get; set; } = new();
    public List<NFLTeam>     NFLTeams       { get; set; } = new();

    // ── Calendar ──────────────────────────────────────────────────────────────

    public int  CurrentYear     { get; set; }
    public int  CurrentWeek     { get; set; }
    public bool IsCollegeSeason { get; set; }

    // ── Player identity ───────────────────────────────────────────────────────

    /// <summary>
    /// ID of the team the player currently coaches at.
    /// Matches CollegeTeam.Id or NFLTeam.Id depending on path.
    /// </summary>
    public string   PlayerTeamId    { get; set; } = "";
    public bool     PlayerOnCollege { get; set; }

    // ── Lookups ───────────────────────────────────────────────────────────────

    public CollegeTeam? GetCollegeTeam(string id) =>
        CollegeTeams.FirstOrDefault(t => t.Id == id);

    public NFLTeam? GetNFLTeam(string id) =>
        NFLTeams.FirstOrDefault(t => t.Id == id);

    public CollegeTeam? PlayerCollegeTeam =>
        PlayerOnCollege ? GetCollegeTeam(PlayerTeamId) : null;

    public NFLTeam? PlayerNFLTeam =>
        !PlayerOnCollege ? GetNFLTeam(PlayerTeamId) : null;

    // ── Standings queries ─────────────────────────────────────────────────────

    /// <summary>
    /// Get all college teams in a conference, sorted by conference wins descending.
    /// </summary>
    public List<CollegeTeam> ConferenceStandings(string conference) =>
        CollegeTeams
            .Where(t => t.Conference == conference)
            .OrderByDescending(t => t.ConferenceWins)
            .ThenByDescending(t => t.Wins)
            .ToList();

    /// <summary>
    /// Get all teams in an NFL division, sorted by wins descending.
    /// </summary>
    public List<NFLTeam> DivisionStandings(string division) =>
        NFLTeams
            .Where(t => t.Division == division)
            .OrderByDescending(t => t.Wins)
            .ToList();

    /// <summary>
    /// Get the current AP-style top 25 — college teams sorted by prestige×wins.
    /// </summary>
    public List<CollegeTeam> ApPoll() =>
        CollegeTeams
            .Where(t => !t.IsPlayerTeam)   // world teams only for poll
            .OrderByDescending(t => t.CurrentStrength * 0.4f + t.Wins * 5f - t.Losses * 3f)
            .Take(25)
            .ToList();

    /// <summary>
    /// NFL playoff picture: top 7 from each conference by wins.
    /// </summary>
    public (List<NFLTeam> AFC, List<NFLTeam> NFC) PlayoffPicture()
    {
        var afc = NFLTeams
            .Where(t => t.Conference == "AFC")
            .OrderByDescending(t => t.Wins)
            .Take(7).ToList();
        var nfc = NFLTeams
            .Where(t => t.Conference == "NFC")
            .OrderByDescending(t => t.Wins)
            .Take(7).ToList();
        return (afc, nfc);
    }

    // ── Conference helpers ─────────────────────────────────────────────────────

    public IEnumerable<string> AllCollegeConferences =>
        CollegeTeams.Select(t => t.Conference).Distinct().OrderBy(c => c);

    public IEnumerable<string> AllNFLDivisions =>
        NFLTeams.Select(t => t.Division).Distinct().OrderBy(d => d);

    // ── Job market queries ─────────────────────────────────────────────────────

    /// <summary>
    /// College teams currently hot-seat or likely to have openings.
    /// Used by EventPool to generate job posting events.
    /// </summary>
    public List<CollegeTeam> HotSeatPrograms() =>
        CollegeTeams
            .Where(t => !t.IsPlayerTeam && t.HCJobSecurity < 35)
            .OrderBy(t => t.HCJobSecurity)
            .ToList();

    public List<NFLTeam> HotSeatNFLTeams() =>
        NFLTeams
            .Where(t => !t.IsPlayerTeam && t.HCJobSecurity < 35)
            .OrderBy(t => t.HCJobSecurity)
            .ToList();

    /// <summary>
    /// Teams at a given prestige tier — used for appropriately-leveled job offers.
    /// </summary>
    public List<CollegeTeam> TeamsByPrestige(int minPrestige, int maxPrestige) =>
        CollegeTeams
            .Where(t => t.Prestige >= minPrestige && t.Prestige <= maxPrestige)
            .ToList();

    // ── Summary ───────────────────────────────────────────────────────────────

    public WorldSummary GetSummary() => new()
    {
        TotalCollegeTeams   = CollegeTeams.Count,
        TotalNFLTeams       = NFLTeams.Count,
        CurrentYear         = CurrentYear,
        TopCollegeTeam      = ApPoll().FirstOrDefault()?.FullName ?? "—",
        PlayerTeamRecord    = GetPlayerRecord(),
    };

    private string GetPlayerRecord()
    {
        if (PlayerOnCollege)
            return PlayerCollegeTeam?.RecordDisplay ?? "—";
        return PlayerNFLTeam?.RecordDisplay ?? "—";
    }
}

public class WorldSummary
{
    public int      TotalCollegeTeams   { get; set; }
    public int      TotalNFLTeams       { get; set; }
    public int      CurrentYear         { get; set; }
    public string   TopCollegeTeam      { get; set; } = "";
    public string   PlayerTeamRecord    { get; set; } = "";
}

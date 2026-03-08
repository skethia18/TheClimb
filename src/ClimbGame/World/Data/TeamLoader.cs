using System.Text.Json;
using ClimbGame.Data;

namespace ClimbGame.World;

/// <summary>
/// Reads all team JSON files from disk and constructs the full list of
/// CollegeTeam and NFLTeam templates. Does NOT generate staff/rosters —
/// that's WorldBuilder's job. TeamLoader is pure data hydration.
/// </summary>
public static class TeamLoader
{
    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling         = JsonCommentHandling.Skip,
        AllowTrailingCommas         = true,
    };

    // ── College ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Load all college teams from a directory containing conference JSON files.
    /// Expected layout: college/sec.json, college/big_ten.json, etc.
    /// </summary>
    public static List<CollegeTeam> LoadCollegeTeams(string dataDir)
    {
        var teams  = new List<CollegeTeam>();
        var dir    = Path.Combine(dataDir, "college");

        if (!Directory.Exists(dir))
            throw new DirectoryNotFoundException($"College data directory not found: {dir}");

        foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
        {
            var json = File.ReadAllText(file);
            var conf = JsonSerializer.Deserialize<ConferenceFile>(json, _jsonOpts);
            if (conf?.Teams == null) continue;

            foreach (var t in conf.Teams)
                teams.Add(HydrateCollegeTeam(t, conf));
        }

        return teams;
    }

    /// <summary>
    /// Load a single conference file. Useful for targeted testing.
    /// </summary>
    public static List<CollegeTeam> LoadConference(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var conf = JsonSerializer.Deserialize<ConferenceFile>(json, _jsonOpts)
                   ?? throw new InvalidDataException($"Failed to parse: {filePath}");

        return conf.Teams.Select(t => HydrateCollegeTeam(t, conf)).ToList();
    }

    private static CollegeTeam HydrateCollegeTeam(TeamTemplate t, ConferenceFile conf)
    {
        // Derive conference tier from the conference-level "tier" field
        string confTier = conf.Tier switch
        {
            "P4"    => "P4",
            "G5"    => "G5",
            _       => "G5",
        };

        return new CollegeTeam
        {
            Id              = t.Id,
            Name            = t.Name,
            Nickname        = t.Nickname,
            Conference      = t.Conference,
            Division        = t.Division,
            ConferenceTier  = confTier,
            ProgramTier     = t.Tier,
            Prestige        = t.Prestige,
            City            = t.City,
            State           = t.State,
            PrimaryColor    = ParseColor(t.PrimaryColor),
            SecondaryColor  = ParseColor(t.SecondaryColor),
            StadiumName     = t.StadiumName,
            StadiumCapacity = t.StadiumCapacity,
            RecruitingBudget= t.RecruitingBudget,
            RecruitingRegion= t.RecruitingRegion,
            HistoricalTitles= t.HistoricalTitles,
            Archetype       = ParseArchetype(t.ProgramArchetype),
            ADPersonality   = ParseAdPersonality(t.AdPersonality),
            Wins            = t.RecentRecord.Length > 0 ? t.RecentRecord[0] : 6,
            Losses          = t.RecentRecord.Length > 1 ? t.RecentRecord[1] : 6,
            HCJobSecurity   = t.JobSecurity,
            Notes           = t.Notes,

            // Computed from prestige — WorldBuilder will refine with roster/staff
            CurrentStrength = PrestigeToStrength(t.Prestige, t.Tier),
            TeamMorale      = 60 + (t.Prestige - 50) / 5,
        };
    }

    // ── NFL ───────────────────────────────────────────────────────────────────

    /// <summary>
    /// Load all NFL teams from afc.json and nfc.json.
    /// </summary>
    public static List<NFLTeam> LoadNFLTeams(string dataDir)
    {
        var teams  = new List<NFLTeam>();
        var dir    = Path.Combine(dataDir, "nfl");

        if (!Directory.Exists(dir))
            throw new DirectoryNotFoundException($"NFL data directory not found: {dir}");

        foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
        {
            var json = File.ReadAllText(file);
            var conf = JsonSerializer.Deserialize<NFLConferenceFile>(json, _jsonOpts);
            if (conf?.Teams == null) continue;

            foreach (var t in conf.Teams)
                teams.Add(HydrateNFLTeam(t, conf));
        }

        return teams;
    }

    private static NFLTeam HydrateNFLTeam(NFLTeamTemplate t, NFLConferenceFile conf)
    {
        return new NFLTeam
        {
            Id              = t.Id,
            Name            = t.Name,
            Nickname        = t.Nickname,
            Conference      = t.Conference,
            Division        = t.Division,
            Prestige        = t.Prestige,
            City            = t.City,
            State           = t.State,
            PrimaryColor    = ParseColor(t.PrimaryColor),
            SecondaryColor  = ParseColor(t.SecondaryColor),
            StadiumName     = t.StadiumName,
            StadiumCapacity = t.StadiumCapacity,
            MarketSize      = ParseEnum<MarketSize>(t.MarketSize, MarketSize.Medium),
            OwnerPersonality= ParseEnum<OwnerPersonality>(t.OwnerPersonality, OwnerPersonality.Supportive),
            CapSpending     = ParseEnum<CapSpending>(t.CapSpending, CapSpending.Medium),
            ScoutingReputation = t.ScoutingReputation,
            Archetype       = ParseArchetype(t.ProgramArchetype),
            Wins            = t.RecentRecord.Length > 0 ? t.RecentRecord[0] : 9,
            Losses          = t.RecentRecord.Length > 1 ? t.RecentRecord[1] : 8,
            HCJobSecurity   = t.JobSecurity,
            Notes           = t.Notes,

            CurrentStrength = (t.Prestige + t.ScoutingReputation) / 2,
            TeamMorale      = 60 + (t.Prestige - 70) / 4,
        };
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static (int R, int G, int B) ParseColor(int[] rgb) =>
        rgb.Length >= 3 ? (rgb[0], rgb[1], rgb[2]) : (128, 128, 128);

    private static ProgramArchetype ParseArchetype(string raw) =>
        Enum.TryParse<ProgramArchetype>(raw.Replace(" ", "_"), ignoreCase: true, out var v) ? v : ProgramArchetype.Steady;

    private static AdPersonality ParseAdPersonality(string raw) =>
        Enum.TryParse<AdPersonality>(raw, ignoreCase: true, out var v) ? v : AdPersonality.Moderate;

    private static T ParseEnum<T>(string raw, T fallback) where T : struct, Enum =>
        Enum.TryParse<T>(raw.Replace(" ", "_"), ignoreCase: true, out var v) ? v : fallback;

    /// <summary>
    /// Convert prestige (35-99) to a team strength rating (40-95) with tier-based variance.
    /// P4_Established programs start stronger at the same prestige than G5_Lower.
    /// </summary>
    private static int PrestigeToStrength(int prestige, string tier)
    {
        float baseStrength = 40f + (prestige - 35f) / (99f - 35f) * 55f;

        float tierMod = tier switch
        {
            "P4_Established"    =>  4f,
            "P4_Rebuilding"     =>  0f,
            "G5_Upper"          => -3f,
            "G5_Mid"            => -6f,
            "G5_Lower"          => -9f,
            _                   =>  0f,
        };

        return Math.Clamp((int)(baseStrength + tierMod), 35, 95);
    }
}

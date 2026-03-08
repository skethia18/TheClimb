namespace ClimbGame.World;

/// <summary>
/// Simulates one week of football for all non-player teams.
/// Called every time the player advances a week in the Career Hub.
/// Keeps standings, job security, and team morale alive across the world.
/// </summary>
public class WorldSim
{
    private readonly Random _rng;

    // Approximate week indices within a 52-week college year cycle
    // (mirrors the SeasonStateMachine calendar structure)
    private const int CollegeSeasonStart = 19;  // ~week 20
    private const int CollegeSeasonEnd   = 30;  // ~week 31
    private const int NFLSeasonStart     = 19;
    private const int NFLSeasonEnd       = 36;

    public WorldSim(int seed = 0)
    {
        _rng = seed == 0 ? new Random() : new Random(seed);
    }

    // ── Main tick ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Advance all world teams one week.
    /// Call this every time the player clicks End Week.
    /// </summary>
    public void TickWeek(WorldState world)
    {
        int week = world.CurrentWeek % 52;   // normalize to within-year position

        foreach (var team in world.CollegeTeams.Where(t => !t.IsPlayerTeam))
            TickCollegeTeam(team, week);

        foreach (var team in world.NFLTeams.Where(t => !t.IsPlayerTeam))
            TickNFLTeam(team, week);

        world.CurrentWeek++;
    }

    private void TickCollegeTeam(CollegeTeam team, int week)
    {
        if (week < CollegeSeasonStart || week > CollegeSeasonEnd) return;

        bool isConference = week >= 22;
        bool win          = _rng.NextSingle() < WinProb(team.CurrentStrength, 60f);

        if (win)
        {
            team.Wins++;
            if (isConference) team.ConferenceWins++;
            team.TeamMorale    = Math.Clamp(team.TeamMorale    + 5,  0, 100);
            team.HCJobSecurity = Math.Clamp(team.HCJobSecurity + 3,  0, 100);
        }
        else
        {
            team.Losses++;
            if (isConference) team.ConferenceLosses++;
            team.TeamMorale    = Math.Clamp(team.TeamMorale    - 7,  0, 100);
            team.HCJobSecurity = Math.Clamp(team.HCJobSecurity - 5,  0, 100);
        }

        // Strength drifts slightly with morale
        team.CurrentStrength = Math.Clamp(
            team.CurrentStrength + (team.TeamMorale >= 60 ? 1 : -1), 20, 98);
    }

    private void TickNFLTeam(NFLTeam team, int week)
    {
        if (week < NFLSeasonStart || week > NFLSeasonEnd) return;

        bool win = _rng.NextSingle() < WinProb(team.CurrentStrength, 65f);

        if (win)
        {
            team.Wins++;
            team.TeamMorale    = Math.Clamp(team.TeamMorale    + 4,  0, 100);
            team.HCJobSecurity = Math.Clamp(team.HCJobSecurity + 3,  0, 100);
        }
        else
        {
            team.Losses++;
            team.TeamMorale    = Math.Clamp(team.TeamMorale    - 6,  0, 100);
            team.HCJobSecurity = Math.Clamp(team.HCJobSecurity - 4,  0, 100);
        }

        team.CurrentStrength = Math.Clamp(
            team.CurrentStrength + (team.TeamMorale >= 60 ? 1 : -1), 30, 99);
    }

    // ── End of season ─────────────────────────────────────────────────────────

    /// <summary>
    /// Resolve end-of-season: fire hot-seat coaches, reset records.
    /// Call this once after the final regular season week completes.
    /// </summary>
    public void EndSeason(WorldState world)
    {
        foreach (var team in world.CollegeTeams.Where(t => !t.IsPlayerTeam))
            ResolveCollegeOffseason(team);

        foreach (var team in world.NFLTeams.Where(t => !t.IsPlayerTeam))
            ResolveNFLOffseason(team);

        world.CurrentYear++;
        world.CurrentWeek = 0;
    }

    private void ResolveCollegeOffseason(CollegeTeam team)
    {
        // Fire HC if job security collapsed below threshold
        if (team.HCJobSecurity < 25 && team.Staff.HeadCoach != null)
        {
            team.Staff.HeadCoach = StaffFactory.GenerateHeadCoach(
                _rng, team.Prestige, team.Archetype);
            team.HCJobSecurity   = 55;   // new hire grace period
            team.RecruitingMomentum = Math.Max(20, team.RecruitingMomentum - 15);
        }

        // Prestige decays slightly for losing programs, grows for winners
        int winDelta = team.Wins - team.Losses;
        team.Prestige = Math.Clamp(team.Prestige + Math.Sign(winDelta), 30, 99);

        // Reset season records
        team.Wins = team.Losses = team.ConferenceWins = team.ConferenceLosses = 0;

        // Morale regression toward 65
        team.TeamMorale = team.TeamMorale > 65
            ? Math.Clamp(team.TeamMorale - 5, 65, 100)
            : Math.Clamp(team.TeamMorale + 5, 0,  65);
    }

    private void ResolveNFLOffseason(NFLTeam team)
    {
        if (team.HCJobSecurity < 25 && team.Staff.HeadCoach != null)
        {
            team.Staff.HeadCoach = StaffFactory.GenerateNFLHeadCoach(
                _rng, team.Prestige, team.Archetype);
            team.HCJobSecurity = 55;
        }

        team.Wins = team.Losses = team.DivisionWins = 0;

        team.TeamMorale = team.TeamMorale > 65
            ? Math.Clamp(team.TeamMorale - 5, 65, 100)
            : Math.Clamp(team.TeamMorale + 5, 0,  65);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Sigmoid win probability. teamStrength and leagueAvg are both 0-100.
    /// A team at average strength wins ~50% of games.
    /// </summary>
    private static float WinProb(float teamStrength, float leagueAvg)
    {
        float delta = (teamStrength - leagueAvg) / 25f;
        return 1f / (1f + MathF.Exp(-delta));
    }
}
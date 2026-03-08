using ClimbGame.Data;
using ClimbGame.Simulation;
using ClimbGame.World;

namespace ClimbGame.Simulation.StateMachine;

/// <summary>
/// The full live state of a season in progress.
/// This is what every phase node reads to make decisions
/// and what gets persisted in the save file.
/// </summary>
public class SeasonContext
{
    // ── Identity ──────────────────────────────────────────────────────────────
    public int          Year            { get; set; }
    public bool         IsCollegePath   { get; set; }
    public string       ProgramName     { get; set; } = "";
    public CoachingRole PlayerRole      { get; set; }
    public PlayerCoach  Coach           { get; set; } = new();

    // ── World reference ───────────────────────────────────────────────────────
    /// <summary>
    /// Reference to the live world state.
    /// Null during headless tests that don't need world context.
    /// EventPool and phase nodes should always null-check before using.
    /// </summary>
    public WorldState?  World           { get; set; }

    // ── Calendar position ─────────────────────────────────────────────────────
    public int          TotalWeeks      { get; set; }
    public int          WeekInPhase     { get; set; }
    public int          PhaseWeekTarget { get; set; }
    public CalendarMonth CurrentMonth   { get; set; } = CalendarMonth.January;
    public SeasonPhase  CurrentPhase    { get; set; } = SeasonPhase.StaffCarousel;

    // ── Record ────────────────────────────────────────────────────────────────
    public int  Wins               { get; set; }
    public int  Losses             { get; set; }
    public int  ConferenceWins     { get; set; }
    public int  ConferenceLosses   { get; set; }
    public int  Streak             { get; set; }
    public int  ConsecutiveLosses  { get; set; }
    public bool WonConference      { get; set; }
    public bool WonChampionship    { get; set; }
    public bool MadeCFP            { get; set; }
    public bool MadeNFLPlayoffs    { get; set; }

    public string RecordDisplay    => $"{Wins}-{Losses}";
    public bool   BowlEligible     => IsCollegePath && Wins >= 6;
    public bool   HasWinningRecord => Wins > Losses;

    // ── Schedule ──────────────────────────────────────────────────────────────
    public Queue<ScheduledOpponent> UpcomingOpponents { get; set; } = new();
    public List<GameResult_>        GameHistory        { get; set; } = new();

    // ── Team health ───────────────────────────────────────────────────────────
    public int  TeamMorale          { get; set; } = 65;
    public int  TeamFatigue         { get; set; } = 0;
    public int  UnitCohesion        { get; set; } = 45;
    public int  DepthChartStability { get; set; } = 75;
    public int  PlayerTrust         { get; set; } = 35;

    // ── Coach metrics ─────────────────────────────────────────────────────────
    public int  JobSecurity         { get; set; } = 65;
    public int  BossRelationship    { get; set; } = 50;
    public int  RecruitingMomentum  { get; set; } = 25;
    public int  SeasonReputation    { get; set; } = 0;
    public int  PressureLevel       { get; set; } = 0;

    // ── Flags ─────────────────────────────────────────────────────────────────
    public bool SeasonOver          { get; set; }
    public bool FiredMidSeason      { get; set; }
    public bool ResignedMidSeason   { get; set; }
    public bool BowlAssigned        { get; set; }
    public string? BowlOpponent     { get; set; }
    public string? CFPOpponent      { get; set; }
    public string? PlayoffOpponent  { get; set; }

    // ── Skill / scheme XP ─────────────────────────────────────────────────────
    public Dictionary<string, int> SchemeXP { get; set; } = new();
    public Dictionary<string, int> SkillXP  { get; set; } = new();

    // ── Event history ─────────────────────────────────────────────────────────
    public List<WeekSnapshot> History  { get; set; } = new();
    public List<LiveEvent>    EventLog { get; set; } = new();

    // ── World convenience accessors ───────────────────────────────────────────

    /// <summary>
    /// The player's current college team. Null if NFL path or world not wired.
    /// </summary>
    public CollegeTeam? PlayerCollegeTeam =>
        IsCollegePath ? World?.PlayerCollegeTeam : null;

    /// <summary>
    /// The player's current NFL team. Null if college path or world not wired.
    /// </summary>
    public NFLTeam? PlayerNFLTeam =>
        !IsCollegePath ? World?.PlayerNFLTeam : null;

    /// <summary>
    /// Conference standings for the player's conference from world state.
    /// Returns empty list if world not wired.
    /// </summary>
    public List<CollegeTeam> ConferenceStandings()
    {
        if (World == null || !IsCollegePath) return new();
        var team = PlayerCollegeTeam;
        return team == null ? new() : World.ConferenceStandings(team.Conference);
    }

    /// <summary>
    /// Teams currently on the hot seat — used by EventPool for job postings.
    /// </summary>
    public List<CollegeTeam> HotSeatCollegeTeams() =>
        World?.HotSeatPrograms() ?? new();

    public List<NFLTeam> HotSeatNFLTeams() =>
        World?.HotSeatNFLTeams() ?? new();

    // ── Computed helpers ──────────────────────────────────────────────────────
    public bool IsOnLosingStreak(int n)  => Streak <= -n;
    public bool IsOnWinStreak(int n)     => Streak >= n;
    public bool IsJobInDanger            => JobSecurity < 25;
    public bool IsHighPressure           => PressureLevel >= 60;
    public bool IsEliminated             => IsCollegePath
        ? (Wins < 6 && (TotalWeeks - WeekInPhase) < 3)
        : false;

    // ── Mutators ──────────────────────────────────────────────────────────────

    public void ApplyGameResult(GameOutcome outcome, bool isConference, bool isRivalry)
    {
        var hist = new GameResult_
        {
            Win       = outcome.Win,
            Score     = outcome.Display,
            IsConf    = isConference,
            IsRivalry = isRivalry,
            Week      = TotalWeeks,
        };
        GameHistory.Add(hist);

        if (outcome.Win)
        {
            Wins++;
            if (isConference) ConferenceWins++;
            Streak            = Streak > 0 ? Streak + 1 : 1;
            ConsecutiveLosses = 0;
            TeamMorale        = Clamp(TeamMorale    + 8,  0, 100);
            JobSecurity       = Clamp(JobSecurity   + 5,  0, 100);
            PlayerTrust       = Clamp(PlayerTrust   + 3,  0, 100);
            PressureLevel     = Clamp(PressureLevel - 8,  0, 100);
            SeasonReputation += outcome.Margin > 21 ? 4 : 2;
        }
        else
        {
            Losses++;
            if (isConference) ConferenceLosses++;
            Streak            = Streak < 0 ? Streak - 1 : -1;
            ConsecutiveLosses++;
            TeamMorale        = Clamp(TeamMorale    - 10, 0, 100);
            JobSecurity       = Clamp(JobSecurity   - 8,  0, 100);
            PlayerTrust       = Clamp(PlayerTrust   - 4,  0, 100);
            PressureLevel     = Clamp(PressureLevel + 12, 0, 100);
        }

        if (Math.Abs(outcome.Margin) >= 21)
        {
            int mod = outcome.Win ? 5 : -10;
            TeamMorale  = Clamp(TeamMorale  + mod, 0, 100);
            JobSecurity = Clamp(JobSecurity + mod, 0, 100);
        }

        if (isRivalry)
        {
            int rivalMod = outcome.Win ? 6 : -8;
            TeamMorale       = Clamp(TeamMorale + rivalMod, 0, 100);
            SeasonReputation += outcome.Win ? 3 : 0;
        }
    }

    public void ApplyWeeklyPassive(SeasonPhase phase)
    {
        if (phase is SeasonPhase.FallCamp or SeasonPhase.NFLTrainingCamp)
            TeamFatigue = Clamp(TeamFatigue + 8, 0, 100);
        else if (phase is SeasonPhase.NFLByeWeek)
            TeamFatigue = Clamp(TeamFatigue - 15, 0, 100);
        else if (phase.GetCategory() == SeasonCategory.Offseason)
            TeamFatigue = Clamp(TeamFatigue - 10, 0, 100);
        else if (phase.GetCategory() == SeasonCategory.RegularSeason)
            TeamFatigue = Clamp(TeamFatigue + 3,  0, 100);

        if (phase.GetCategory() == SeasonCategory.RegularSeason)
            UnitCohesion = Clamp(UnitCohesion + 1, 0, 100);

        if (TeamMorale > 65) TeamMorale = Clamp(TeamMorale - 1, 65, 100);
        if (TeamMorale < 65) TeamMorale = Clamp(TeamMorale + 1, 0,  65);
    }

    public void AddSchemeXP(string cardId, int amount)
    {
        SchemeXP.TryAdd(cardId, 0);
        SchemeXP[cardId] += amount;
    }

    public void AddSkillXP(string skill, int amount)
    {
        SkillXP.TryAdd(skill, 0);
        SkillXP[skill] += amount;
    }

    public StatDelta ComputeDeltaSince(SeasonContext snapshot) => new()
    {
        MoraleDelta      = TeamMorale       - snapshot.TeamMorale,
        JobSecurityDelta = JobSecurity      - snapshot.JobSecurity,
        PlayerTrustDelta = PlayerTrust      - snapshot.PlayerTrust,
        CohesionDelta    = UnitCohesion     - snapshot.UnitCohesion,
        FatigueDelta     = TeamFatigue      - snapshot.TeamFatigue,
        ReputationDelta  = SeasonReputation - snapshot.SeasonReputation,
    };

    public SeasonContext Snapshot() => new()
    {
        TeamMorale       = TeamMorale,
        JobSecurity      = JobSecurity,
        PlayerTrust      = PlayerTrust,
        UnitCohesion     = UnitCohesion,
        TeamFatigue      = TeamFatigue,
        SeasonReputation = SeasonReputation,
    };

    private static int Clamp(int v, int min, int max) => Math.Clamp(v, min, max);
}

// ── Supporting types ──────────────────────────────────────────────────────────

public class ScheduledOpponent
{
    public string Name           { get; set; } = "";
    public int    Rating         { get; set; }
    public bool   IsHome         { get; set; }
    public bool   IsConference   { get; set; }
    public bool   IsRivalry      { get; set; }
    public CalendarMonth Month   { get; set; }
    public string? MatchupNote   { get; set; }
}

public class GameResult_
{
    public bool   Win       { get; set; }
    public string Score     { get; set; } = "";
    public bool   IsConf    { get; set; }
    public bool   IsRivalry { get; set; }
    public int    Week      { get; set; }
}
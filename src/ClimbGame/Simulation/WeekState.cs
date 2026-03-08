namespace ClimbGame.Simulation;

/// <summary>
/// Represents a single week in the season.
/// Drives what events fire, what actions are available,
/// and what the UI shows the player.
/// </summary>
public class WeekState
{
    // ── Identity ─────────────────────────────────────────────────────────
    public int          Year          { get; set; }
    public int          WeekNumber    { get; set; }  // 1-based within the season year
    public CalendarMonth Month        { get; set; }
    public SeasonPhase  Phase         { get; set; }
    public bool         IsCollegePath { get; set; }

    // ── Game week data (null if no game this week) ────────────────────────
    public GameWeek?    ScheduledGame { get; set; }

    // ── Action point budget ───────────────────────────────────────────────
    /// <summary>
    /// How many action points the player has to spend this week.
    /// Varies by phase — game weeks are tighter, bye weeks are generous.
    /// </summary>
    public int ActionPoints { get; set; } = 3;

    // ── Flags ─────────────────────────────────────────────────────────────
    public bool IsGameWeek      => ScheduledGame != null;
    public bool IsByeWeek       => Phase == SeasonPhase.NFLByeWeek;
    public bool IsPostseason    => Phase.GetCategory() == SeasonCategory.Postseason;
    public bool IsCarouselWeek  => Phase.GetCategory() == SeasonCategory.StaffCarousel;
    public bool RecruitingLive  => Phase.IsRecruitingLive();
    public bool HiringWindowOpen => Phase.IsHiringWindow();

    // ── Display helpers ───────────────────────────────────────────────────
    public string PhaseDisplay  => Phase.DisplayName();
    public string WeekLabel     => $"Week {WeekNumber}  —  {Month}  {Year}";
    public string ContextSummary =>
    IsGameWeek
        ? $"GAME WEEK — {ScheduledGame!.Opponent} ({(ScheduledGame.IsHome ? "HOME" : "AWAY")})"
        : IsCarouselWeek
        ? "STAFF CAROUSEL — Jobs are opening across the country."
        : IsByeWeek
        ? "BYE WEEK — Extra time to develop, recruit, and prepare."
        : Phase.DisplayName();
}

/// <summary>
/// Data about a scheduled game this week.
/// </summary>
public class GameWeek
{
    public string Opponent        { get; set; } = "";
    public bool   IsHome          { get; set; }
    public bool   IsRivalry       { get; set; }
    public bool   IsConference    { get; set; }
    public bool   IsPostseason    { get; set; }
    public int    OpponentStrength { get; set; } = 50; // 0-100

    // Filled in after the game resolves
    public GameResult? Result     { get; set; }
}

/// <summary>
/// Result of a resolved game.
/// </summary>
public class GameResult
{
    public int  TeamScore         { get; set; }
    public int  OpponentScore     { get; set; }
    public bool Win               => TeamScore > OpponentScore;
    public int  MarginOfVictory   => TeamScore - OpponentScore;
    public int  TotalYards        { get; set; }
    public int  Turnovers         { get; set; }
    public int  OpponentTurnovers { get; set; }

    public string ScoreDisplay    => $"{TeamScore} - {OpponentScore}";
    public string ResultLabel     => Win ? "W" : "L";
}


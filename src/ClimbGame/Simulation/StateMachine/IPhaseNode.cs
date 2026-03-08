using ClimbGame.Simulation;

namespace ClimbGame.Simulation.StateMachine;

/// <summary>
/// A phase node represents one distinct period of the football calendar.
/// It runs for one or more weeks, fires events, and then evaluates
/// exit conditions to determine what phase comes next.
/// </summary>
public interface IPhaseNode
{
    SeasonPhase Phase { get; }

    /// <summary>
    /// Called when this phase is first entered.
    /// Use to set up phase-specific state.
    /// </summary>
    void OnEnter(SeasonContext ctx);

    /// <summary>
    /// Called once per week while this phase is active.
    /// Returns a WeekSnapshot describing what happened.
    /// Does NOT advance to the next phase — that is the machine's job.
    /// </summary>
    WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision);

    /// <summary>
    /// Called after each Tick to determine if this phase is complete.
    /// </summary>
    bool IsComplete(SeasonContext ctx);

    /// <summary>
    /// Evaluate all exit transitions and return the next phase node.
    /// Returns null if the season is over.
    /// </summary>
    IPhaseNode? GetNextPhase(SeasonContext ctx);

    /// <summary>
    /// Called when this phase ends (before the next OnEnter).
    /// </summary>
    void OnExit(SeasonContext ctx);
}

/// <summary>
/// The result of one week's simulation tick.
/// Returned to the UI to display what happened.
/// </summary>
public class WeekSnapshot
{
    public int              WeekNumber    { get; set; }
    public SeasonPhase      Phase         { get; set; }
    public CalendarMonth    Month         { get; set; }
    public int              Year          { get; set; }
    public int              ActionPoints  { get; set; }

    // Game data (null if no game this week)
    public GameWeekData?    Game          { get; set; }
    public GameOutcome?     GameResult    { get; set; }

    // What happened
    public List<LiveEvent>  Events        { get; set; } = new();
    public List<string>     ActionEffects { get; set; } = new();

    // State deltas (for UI to animate changes)
    public StatDelta        Delta         { get; set; } = new();

    public bool IsGameWeek  => Game != null;
    public string Label     => $"{Phase.DisplayName()}  —  {Month} {Year}";
}

/// <summary>
/// A game scheduled for this week.
/// </summary>
public class GameWeekData
{
    public string Opponent          { get; set; } = "";
    public int    OpponentRating    { get; set; }  // 0-100
    public bool   IsHome            { get; set; }
    public bool   IsConference      { get; set; }
    public bool   IsRivalry         { get; set; }
    public bool   IsPostseason      { get; set; }
    public string MatchupContext    { get; set; } = ""; // "Must win", "Trap game" etc.
}

/// <summary>
/// The outcome of a resolved game.
/// </summary>
public class GameOutcome
{
    public int  TeamScore        { get; set; }
    public int  OppScore         { get; set; }
    public int  TotalYards       { get; set; }
    public int  Turnovers        { get; set; }
    public int  OppTurnovers     { get; set; }
    public bool Win              => TeamScore > OppScore;
    public int  Margin           => TeamScore - OppScore;
    public string Display        => $"{TeamScore}-{OppScore}";
    public string ResultLabel    => Win ? "W" : "L";
}

/// <summary>
/// A narrative event that fired this week.
/// </summary>
public class LiveEvent
{
    public LiveEventType    Type        { get; set; }
    public string           Headline    { get; set; } = "";
    public string           Detail      { get; set; } = "";
    public bool             RequiresDecision { get; set; }
    public List<EventChoice> Choices    { get; set; } = new();
}

public class EventChoice
{
    public string Label       { get; set; } = "";
    public string Description { get; set; } = "";
    // Effects applied to SeasonContext when chosen
    public Dictionary<string, int> Effects { get; set; } = new();
}

public enum LiveEventType
{
    GameResult,
    Injury,
    Recovery,
    RecruitUpdate,
    StaffNews,
    JobPosting,
    PlayerConversation,
    BossConversation,
    MediaStory,
    ConferenceStanding,
    SchemeBreakthrough,
    PersonalMilestone,
}

/// <summary>
/// Changes to tracked stats this week — used by UI to show deltas.
/// </summary>
public class StatDelta
{
    public int MoraleDelta       { get; set; }
    public int JobSecurityDelta  { get; set; }
    public int PlayerTrustDelta  { get; set; }
    public int CohesionDelta     { get; set; }
    public int FatigueDelta      { get; set; }
    public int ReputationDelta   { get; set; }
}

/// <summary>
/// The player's chosen actions for this week.
/// </summary>
public class WeeklyDecision
{
    public List<WeeklyAction> Actions   { get; set; } = new();
    public string? SchemeCardFocus      { get; set; }
    public string? RecruitTarget        { get; set; }
    public string? EventChoiceId        { get; set; }

    public static WeeklyDecision AutoResolve() => new()
    {
        Actions = new() { new WeeklyAction(WeeklyActionType.ExtraFilmSession) }
    };
}

public class WeeklyAction
{
    public WeeklyActionType Type { get; set; }
    public WeeklyAction(WeeklyActionType t) => Type = t;
}

public enum WeeklyActionType
{
    ExtraFilmSession,
    PlayerMeeting,
    RecruitingCall,
    StaffMeeting,
    SchemeInstall,
    Rest,
    CommunityEvent,
    AnalyzeOpponent,
    NetworkingCall,
    SelfScout,
}

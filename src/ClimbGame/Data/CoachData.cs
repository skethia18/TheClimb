namespace ClimbGame.Data;

public enum CoachingRole
{
    GraduateAssistant,
    QualityControl,
    PositionCoach,
    PassGameCoordinator,
    RunGameCoordinator,
    OffensiveCoordinator,
    DefensiveCoordinator,
    SpecialTeamsCoordinator,
    HeadCoach,
    NFLAssistant,
    NFLPositionCoach,
    NFLCoordinator,
    NFLHeadCoach
}

public enum PositionGroup
{
    Quarterback,
    WideReceiver,
    RunningBack,
    TightEnd,
    OffensiveLine,
    DefensiveLine,
    EdgeRusher,
    InsideLinebracker,
    OutsideLinebacker,
    DefensiveBack,
    SpecialTeams
}

public enum CoachingSide { Offense, Defense, SpecialTeams }

public class PersonalityProfile
{
    // Five axes — each 0-100
    // Low = left pole, High = right pole
    public int ControlAxis { get; set; } = 50; // 0=Control-Dominant, 100=Collaborative
    public int ProcessAxis { get; set; } = 50; // 0=Process-Driven,   100=Instinct-Led
    public int LoyaltyAxis { get; set; } = 50; // 0=Player-First,     100=Program-First
    public int EmotionAxis { get; set; } = 50; // 0=Emotionally-Open, 100=Even-Keeled
    public int AmbitionAxis { get; set; } = 50; // 0=Ambitious,        100=Builder
    
    public string DerivedArchetype => CalculateArchetype();

    private string CalculateArchetype()
    {
        bool dominant     = ControlAxis  < 35;
        bool collab       = ControlAxis  > 65;
        bool process      = ProcessAxis  < 35;
        bool instinct     = ProcessAxis  > 65;
        bool playerFirst  = LoyaltyAxis  < 35;
        bool programFirst = LoyaltyAxis  > 65;
        bool emotional    = EmotionAxis  < 35;
        bool evenKeeled   = EmotionAxis  > 65;
        bool ambitious    = AmbitionAxis < 35;
        bool builder      = AmbitionAxis > 65;

        // Strong combos first
        if (dominant    && process      && programFirst) return "The General";
        if (collab      && playerFirst  && emotional)    return "The Player's Coach";
        if (process     && evenKeeled   && collab)       return "The Scientist";
        if (ambitious   && instinct     && emotional)    return "The Climber";
        if (builder     && process      && programFirst) return "The Lifer";
        if (dominant    && emotional    && ambitious)    return "The Firestarter";
        if (collab      && playerFirst  && evenKeeled)   return "The Diplomat";
        if (builder     && collab       && programFirst) return "The Loyalist";

        // Single-axis fallback — whichever axis deviates most from 50
        int[] deltas = {
            Math.Abs(ControlAxis  - 50),
            Math.Abs(ProcessAxis  - 50),
            Math.Abs(LoyaltyAxis  - 50),
            Math.Abs(EmotionAxis  - 50),
            Math.Abs(AmbitionAxis - 50),
        };
        int dominantAxis = Array.IndexOf(deltas, deltas.Max());

        return dominantAxis switch
        {
            0 => ControlAxis  < 50 ? "The General"        : "The Diplomat",
            1 => ProcessAxis  < 50 ? "The Scientist"       : "The Instinctive",
            2 => LoyaltyAxis  < 50 ? "The Player's Coach"  : "The Company Man",
            3 => EmotionAxis  < 50 ? "The Firestarter"     : "The Even Keel",
            4 => AmbitionAxis < 50 ? "The Climber"         : "The Builder",
            _ => "The Journeyman"
        };
    }
}

public class CoachSkills
{
    // Technical skills 0-100
    public int Quarterback       { get; set; } = 1;
    public int WideReceiver      { get; set; } = 1;
    public int RunningBack       { get; set; } = 1;
    public int TightEnd          { get; set; } = 1;
    public int OffensiveLine     { get; set; } = 1;
    public int DefensiveLine     { get; set; } = 1;
    public int EdgeRusher        { get; set; } = 1;
    public int InsideLinebacker  { get; set; } = 1;
    public int OutsideLinebacker { get; set; } = 1;
    public int DefensiveBack     { get; set; } = 1;
    public int SpecialTeams      { get; set; } = 1;

    // Intangibles 0-100
    public int Charisma          { get; set; } = 10;
    public int Leadership        { get; set; } = 10;
    public int Intelligence      { get; set; } = 10;
    public int Recruiting        { get; set; } = 1;
    public int PlayerDevelopment { get; set; } = 1;
    public int Composure         { get; set; } = 10;
    public int Adaptability      { get; set; } = 10;
    public int Integrity         { get; set; } = 50;

    public int GetTechnicalSkill(PositionGroup group) => group switch
    {
        PositionGroup.Quarterback       => Quarterback,
        PositionGroup.WideReceiver      => WideReceiver,
        PositionGroup.RunningBack       => RunningBack,
        PositionGroup.TightEnd          => TightEnd,
        PositionGroup.OffensiveLine     => OffensiveLine,
        PositionGroup.DefensiveLine     => DefensiveLine,
        PositionGroup.EdgeRusher        => EdgeRusher,
        PositionGroup.InsideLinebracker => InsideLinebacker,
        PositionGroup.OutsideLinebacker => OutsideLinebacker,
        PositionGroup.DefensiveBack     => DefensiveBack,
        PositionGroup.SpecialTeams      => SpecialTeams,
        _ => 1
    };
}

public class PlayerCoach
{
    public string FirstName          { get; set; } = "";
    public string LastName           { get; set; } = "";
    public string FullName           => $"{FirstName} {LastName}";
    public int Age                   { get; set; } = 28;
    public CoachingRole StartingRole { get; set; } = CoachingRole.GraduateAssistant;
    public PositionGroup Specialty   { get; set; } = PositionGroup.DefensiveBack;
    public CoachingSide Side         { get; set; } = CoachingSide.Defense;
    public PersonalityProfile Personality { get; set; } = new();
    public CoachSkills Skills        { get; set; } = new();
    public int ReputationTier        { get; set; } = 0;
    public List<string> ReputationTags { get; set; } = new();
    public int SeasonYear            { get; set; } = 1;
}
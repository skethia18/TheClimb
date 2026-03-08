using System.Text.Json.Serialization;
using ClimbGame.Data; 

namespace ClimbGame.World;

// ── JSON deserialization DTOs ─────────────────────────────────────────────────
// These mirror the JSON schema exactly so System.Text.Json can hydrate them.

public class ConferenceFile
{
    [JsonPropertyName("conference")]   public string       Conference { get; set; } = "";
    [JsonPropertyName("fullName")]     public string       FullName   { get; set; } = "";
    [JsonPropertyName("tier")]         public string       Tier       { get; set; } = "";
    [JsonPropertyName("teams")]        public List<TeamTemplate> Teams { get; set; } = new();
}

public class NFLConferenceFile
{
    [JsonPropertyName("conference")]   public string       Conference { get; set; } = "";
    [JsonPropertyName("teams")]        public List<NFLTeamTemplate> Teams { get; set; } = new();
}

public class TeamTemplate
{
    [JsonPropertyName("id")]                public string       Id                  { get; set; } = "";
    [JsonPropertyName("name")]              public string       Name                { get; set; } = "";
    [JsonPropertyName("nickname")]          public string       Nickname            { get; set; } = "";
    [JsonPropertyName("conference")]        public string       Conference          { get; set; } = "";
    [JsonPropertyName("division")]          public string       Division            { get; set; } = "";
    [JsonPropertyName("tier")]              public string       Tier                { get; set; } = "";
    [JsonPropertyName("prestige")]          public int          Prestige            { get; set; }
    [JsonPropertyName("city")]              public string       City                { get; set; } = "";
    [JsonPropertyName("state")]             public string       State               { get; set; } = "";
    [JsonPropertyName("primaryColor")]      public int[]        PrimaryColor        { get; set; } = [0, 0, 0];
    [JsonPropertyName("secondaryColor")]    public int[]        SecondaryColor      { get; set; } = [128, 128, 128];
    [JsonPropertyName("stadiumName")]       public string       StadiumName         { get; set; } = "";
    [JsonPropertyName("stadiumCapacity")]   public int          StadiumCapacity     { get; set; }
    [JsonPropertyName("recruitingBudget")]  public int          RecruitingBudget    { get; set; }
    [JsonPropertyName("recruitingRegion")]  public List<string> RecruitingRegion    { get; set; } = new();
    [JsonPropertyName("historicalTitles")]  public int          HistoricalTitles    { get; set; }
    [JsonPropertyName("recentRecord")]      public int[]        RecentRecord        { get; set; } = [6, 6];
    [JsonPropertyName("programArchetype")]  public string       ProgramArchetype    { get; set; } = "Steady";
    [JsonPropertyName("adPersonality")]     public string       AdPersonality       { get; set; } = "Moderate";
    [JsonPropertyName("jobSecurity")]       public int          JobSecurity         { get; set; } = 60;
    [JsonPropertyName("notes")]             public string       Notes               { get; set; } = "";
}

public class NFLTeamTemplate
{
    [JsonPropertyName("id")]                public string   Id                  { get; set; } = "";
    [JsonPropertyName("name")]              public string   Name                { get; set; } = "";
    [JsonPropertyName("nickname")]          public string   Nickname            { get; set; } = "";
    [JsonPropertyName("conference")]        public string   Conference          { get; set; } = "";
    [JsonPropertyName("division")]          public string   Division            { get; set; } = "";
    [JsonPropertyName("prestige")]          public int      Prestige            { get; set; }
    [JsonPropertyName("city")]              public string   City                { get; set; } = "";
    [JsonPropertyName("state")]             public string   State               { get; set; } = "";
    [JsonPropertyName("primaryColor")]      public int[]    PrimaryColor        { get; set; } = [0, 0, 0];
    [JsonPropertyName("secondaryColor")]    public int[]    SecondaryColor      { get; set; } = [128, 128, 128];
    [JsonPropertyName("stadiumName")]       public string   StadiumName         { get; set; } = "";
    [JsonPropertyName("stadiumCapacity")]   public int      StadiumCapacity     { get; set; }
    [JsonPropertyName("marketSize")]        public string   MarketSize          { get; set; } = "Medium";
    [JsonPropertyName("ownerPersonality")]  public string   OwnerPersonality    { get; set; } = "Supportive";
    [JsonPropertyName("capSpending")]       public string   CapSpending         { get; set; } = "Medium";
    [JsonPropertyName("scoutingReputation")]public int      ScoutingReputation  { get; set; } = 70;
    [JsonPropertyName("recentRecord")]      public int[]    RecentRecord        { get; set; } = [9, 8];
    [JsonPropertyName("programArchetype")]  public string   ProgramArchetype    { get; set; } = "Steady";
    [JsonPropertyName("jobSecurity")]       public int      JobSecurity         { get; set; } = 60;
    [JsonPropertyName("notes")]             public string   Notes               { get; set; } = "";
}

// ── Live runtime models ───────────────────────────────────────────────────────
// Built from templates + procedurally generated staff/roster.
// These live in WorldState and are mutated each simulated week.

public class CollegeTeam
{
    // ── Identity ──────────────────────────────────────────────────────────────
    public string   Id                  { get; set; } = "";
    public string   Name                { get; set; } = "";
    public string   Nickname            { get; set; } = "";
    public string   FullName            => $"{Name} {Nickname}";
    public string   Conference          { get; set; } = "";
    public string   Division            { get; set; } = "";
    public string   ConferenceTier      { get; set; } = "";   // P4, G5
    public string   ProgramTier         { get; set; } = "";   // P4_Established, G5_Upper, etc.
    public int      Prestige            { get; set; }
    public string   City                { get; set; } = "";
    public string   State               { get; set; } = "";
    public (int R, int G, int B) PrimaryColor   { get; set; }
    public (int R, int G, int B) SecondaryColor { get; set; }
    public string   StadiumName         { get; set; } = "";
    public int      StadiumCapacity     { get; set; }
    public string   Notes               { get; set; } = "";

    // ── Program configuration ─────────────────────────────────────────────────
    public int              RecruitingBudget    { get; set; }   // 1-5
    public List<string>     RecruitingRegion    { get; set; } = new();
    public int              HistoricalTitles    { get; set; }
    public ProgramArchetype Archetype           { get; set; }
    public AdPersonality    ADPersonality       { get; set; }

    // ── Live season state ─────────────────────────────────────────────────────
    public int  Wins                { get; set; }
    public int  Losses              { get; set; }
    public int  ConferenceWins      { get; set; }
    public int  ConferenceLosses    { get; set; }
    public int  CurrentStrength     { get; set; }   // 0-100, derived each week
    public int  TeamMorale          { get; set; } = 70;
    public int  RecruitingMomentum  { get; set; } = 40;
    public int  HCJobSecurity       { get; set; } = 60;
    public bool IsPlayerTeam        { get; set; }   // true = the team the player coaches at

    // ── Staff ─────────────────────────────────────────────────────────────────
    public TeamStaff    Staff       { get; set; } = new();
    public AthleticDirector AD      { get; set; } = new();

    // ── Roster ────────────────────────────────────────────────────────────────
    public Roster       Roster      { get; set; } = new();

    // ── Computed ──────────────────────────────────────────────────────────────
    public string RecordDisplay => $"{Wins}-{Losses}";
    public bool   IsBowlEligible => Wins >= 6;
    public string ConferenceRecordDisplay => $"{ConferenceWins}-{ConferenceLosses}";
}

public class NFLTeam
{
    // ── Identity ──────────────────────────────────────────────────────────────
    public string   Id              { get; set; } = "";
    public string   Name            { get; set; } = "";
    public string   Nickname        { get; set; } = "";
    public string   FullName        => $"{Name} {Nickname}";
    public string   City            { get; set; } = "";
    public string   State           { get; set; } = "";
    public string   Conference      { get; set; } = "";
    public string   Division        { get; set; } = "";
    public int      Prestige        { get; set; }
    public (int R, int G, int B) PrimaryColor   { get; set; }
    public (int R, int G, int B) SecondaryColor { get; set; }
    public string   StadiumName     { get; set; } = "";
    public int      StadiumCapacity { get; set; }
    public string   Notes           { get; set; } = "";

    // ── Franchise configuration ───────────────────────────────────────────────
    public MarketSize       MarketSize          { get; set; }
    public OwnerPersonality OwnerPersonality    { get; set; }
    public CapSpending      CapSpending         { get; set; }
    public int              ScoutingReputation  { get; set; }   // 0-100
    public ProgramArchetype Archetype           { get; set; }

    // ── Live season state ─────────────────────────────────────────────────────
    public int  Wins            { get; set; }
    public int  Losses          { get; set; }
    public int  DivisionWins    { get; set; }
    public int  CurrentStrength { get; set; }   // 0-100
    public int  TeamMorale      { get; set; } = 70;
    public int  HCJobSecurity   { get; set; } = 60;
    public bool MadePlayoffs    { get; set; }
    public bool IsPlayerTeam    { get; set; }

    // ── Staff ─────────────────────────────────────────────────────────────────
    public TeamStaff        Staff           { get; set; } = new();
    public ScoutingDept     ScoutingDept    { get; set; } = new();

    // ── Roster ────────────────────────────────────────────────────────────────
    public Roster           Roster          { get; set; } = new();

    // ── Computed ──────────────────────────────────────────────────────────────
    public string RecordDisplay => $"{Wins}-{Losses}";
    public bool   IsPlayoffContender => Wins >= 9;
}

// ── Supporting staff/org models ───────────────────────────────────────────────

public class TeamStaff
{
    public StaffCoach?              HeadCoach       { get; set; }
    public StaffCoach?              OffCoordinator  { get; set; }
    public StaffCoach?              DefCoordinator  { get; set; }
    public List<StaffCoach>         PositionCoaches { get; set; } = new();
    public List<StaffCoach>         AllCoaches      => BuildAll();

    private List<StaffCoach> BuildAll()
    {
        var all = new List<StaffCoach>();
        if (HeadCoach != null)      all.Add(HeadCoach);
        if (OffCoordinator != null) all.Add(OffCoordinator);
        if (DefCoordinator != null) all.Add(DefCoordinator);
        all.AddRange(PositionCoaches);
        return all;
    }
}

public class StaffCoach
{
    public string       Id          { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string       FirstName   { get; set; } = "";
    public string       LastName    { get; set; } = "";
    public string       FullName    => $"{FirstName} {LastName}";
    public CoachingRole Role        { get; set; }
    public int          Age         { get; set; }
    public int          Experience  { get; set; }   // years in coaching
    public int          Rating      { get; set; }   // 0-100 overall effectiveness
    public int          HotSeatRisk { get; set; }   // 0-100, higher = more likely fired
    public CoachPersonality Personality { get; set; }
    public string       Specialty   { get; set; } = "";   // e.g. "Run Game", "Pass Rush"
    public bool         IsHCCandidate { get; set; }       // notable enough to get HC buzz
}

public class AthleticDirector
{
    public string       FirstName   { get; set; } = "";
    public string       LastName    { get; set; } = "";
    public string       FullName    => $"{FirstName} {LastName}";
    public AdPersonality Personality { get; set; }
    public int          JobSecurity { get; set; } = 70;   // AD's own job security
    public int          Expectation { get; set; } = 50;   // 0-100, how demanding are expectations
    public int          Patience    { get; set; } = 50;   // 0-100, how long before firing HC
    public bool         FocusesOnRevenue    { get; set; } // prioritizes money over wins
    public bool         FocusesOnCulture    { get; set; } // prioritizes development
    public string       PressureThreshold   { get; set; } = "Moderate"; // Low/Moderate/High
}

public class ScoutingDept
{
    public List<Scout>  Scouts  { get; set; } = new();
    public int          Budget  { get; set; } = 3;   // 1-5
    public int          Rating  { get; set; } = 70;  // overall dept quality
}

public class Scout
{
    public string   Name        { get; set; } = "";
    public string   Specialty   { get; set; } = "";   // "College", "Southwest", "International"
    public int      Rating      { get; set; } = 70;
    public int      Experience  { get; set; }
}

public class Roster
{
    public List<Player> Players     { get; set; } = new();
    public int          Depth       { get; set; } = 70;    // 0-100, bench quality
    public int          StarterRating { get; set; } = 70;  // avg starter quality

    // Positional unit ratings (derived at build time, updated each season)
    public int          OffenseLine { get; set; } = 70;
    public int          SkillPlayers { get; set; } = 70;
    public int          DefenseFront { get; set; } = 70;
    public int          SecondaryRating { get; set; } = 70;
    public int          SpecialTeams { get; set; } = 70;
}

public class Player
{
    public string   Name        { get; set; } = "";
    public string   Position    { get; set; } = "";
    public int      Year        { get; set; }   // 1-4 college, 1-15+ NFL
    public int      Rating      { get; set; }   // 0-100
    public int      Stars       { get; set; }   // 1-5, college only
    public bool     IsStarter   { get; set; }
    public bool     IsInjured   { get; set; }
    public int      DraftGrade  { get; set; }   // NFL prospect grade, 0-100
}

// ── Enums ─────────────────────────────────────────────────────────────────────

public enum ProgramArchetype
{
    Dynasty, Legacy, Resurgent, Rebuilding, Overachiever,
    Boom_Bust, Steady, System, Resource_Rich, Academic,
    Identity, Volatile, Streaky, Win_Now, Analytics,
    Post_Dynasty, Contender, Cursed, Transitioning
}

public enum AdPersonality
{
    Patient, Moderate, Demanding, Supportive, Impatient
}

public enum OwnerPersonality
{
    Hands_Off, Engaged, Aggressive, Demanding, Supportive,
    Impatient, Meddling, Controlling, Stable, Committee
}

public enum MarketSize   { Small, Medium, Large }
public enum CapSpending  { Low, Medium, High }

public enum CoachPersonality
{
    Demanding, Players_Coach, Analytical, Motivator,
    Disciplinarian, Innovative, Conservative, Charismatic
}

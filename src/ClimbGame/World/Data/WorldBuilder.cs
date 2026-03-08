namespace ClimbGame.World;

/// <summary>
/// Assembles the complete WorldState at career start.
/// 
/// Flow:
///   1. TeamLoader reads all JSON files → bare CollegeTeam/NFLTeam objects
///   2. WorldBuilder generates Staff + Roster for every team
///   3. Returns a fully-populated WorldState ready for WorldSim
///
/// This runs once when a career starts. The result is serialized to the save file.
/// Never runs again — WorldSim mutates the WorldState from that point on.
/// </summary>
/// 

public class WorldBuilder
{
    private readonly string _dataDir;
    private readonly Random _rng;

    /// <param name="dataDir">
    ///   Root of the team data folder.
    ///   Expected structure:
    ///     dataDir/college/sec.json
    ///     dataDir/college/big_ten.json
    ///     ...
    ///     dataDir/nfl/afc.json
    ///     dataDir/nfl/nfc.json
    /// </param>
    /// <param name="seed">
    ///   World generation seed. 0 = random. Fixed seed = reproducible world.
    /// </param>
    public WorldBuilder(string dataDir, int seed = 0)
    {
        _dataDir    = dataDir;
        _rng        = seed == 0 ? new Random() : new Random(seed);
    }

    // ── Main entry point ──────────────────────────────────────────────────────

    /// <summary>
    /// Build the full world. Takes ~30-50ms for 146 teams.
    /// </summary>
    /// <param name="playerTeamId">
    ///   The ID of the team the player is starting at.
    ///   That team's staff will NOT be auto-generated (player's team is managed separately).
    /// </param>
    /// <param name="isCollegePath">Whether the player is on the college path.</param>
    /// <param name="startYear">The year the career begins.</param>
    public WorldState Build(string playerTeamId, bool isCollegePath, int startYear)
    {
        // ── 1. Load team templates from JSON ──────────────────────────────────
        var collegeTeams    = TeamLoader.LoadCollegeTeams(_dataDir);
        var nflTeams        = TeamLoader.LoadNFLTeams(_dataDir);

        // ── 2. Generate staff + roster for every team ─────────────────────────
        foreach (var team in collegeTeams)
        {
            team.IsPlayerTeam = (team.Id == playerTeamId && isCollegePath);

            if (!team.IsPlayerTeam)
            {
                // World teams get fully generated staff
                team.Staff  = StaffFactory.BuildCollegeStaff(_rng, team.Prestige, team.Archetype);
                team.AD     = StaffFactory.GenerateAD(_rng, team.Prestige, team.ADPersonality);
                team.Roster = RosterFactory.BuildCollegeRoster(_rng, team.Prestige, team.ProgramTier);
            }
            else
            {
                // Player's team: generate AD and roster but staff is set by career creation
                team.AD     = StaffFactory.GenerateAD(_rng, team.Prestige, team.ADPersonality);
                team.Roster = RosterFactory.BuildCollegeRoster(_rng, team.Prestige, team.ProgramTier);
            }

            // Derive initial current strength from roster quality + prestige
            team.CurrentStrength = ComputeCollegeStrength(team);
        }

        foreach (var team in nflTeams)
        {
            team.IsPlayerTeam = (team.Id == playerTeamId && !isCollegePath);

            if (!team.IsPlayerTeam)
            {
                team.Staff          = StaffFactory.BuildNFLStaff(_rng, team.Prestige, team.Archetype);
                team.ScoutingDept   = StaffFactory.GenerateScoutingDept(_rng, team.ScoutingReputation);
                team.Roster         = RosterFactory.BuildNFLRoster(_rng, team.Prestige, team.CapSpending);
            }
            else
            {
                team.ScoutingDept   = StaffFactory.GenerateScoutingDept(_rng, team.ScoutingReputation);
                team.Roster         = RosterFactory.BuildNFLRoster(_rng, team.Prestige, team.CapSpending);
            }

            team.CurrentStrength = ComputeNFLStrength(team);
        }

        // ── 3. Assemble WorldState ─────────────────────────────────────────────
        return new WorldState
        {
            CollegeTeams    = collegeTeams,
            NFLTeams        = nflTeams,
            CurrentYear     = startYear,
            CurrentWeek     = 0,
            IsCollegeSeason = isCollegePath,
            PlayerTeamId    = playerTeamId,
            PlayerOnCollege = isCollegePath,
        };
    }

    // ── Strength computation ──────────────────────────────────────────────────

    /// <summary>
    /// Composite strength rating for college team. 0-100.
    /// Weights: prestige 40%, roster starters 35%, coaching 25%.
    /// </summary>
    private static int ComputeCollegeStrength(CollegeTeam team)
    {
        float prestigeComponent = team.Prestige * 0.40f;
        float rosterComponent   = team.Roster.StarterRating * 0.35f;
        float coachComponent    = (team.Staff.HeadCoach?.Rating ?? 60) * 0.25f;

        return Math.Clamp((int)(prestigeComponent + rosterComponent + coachComponent), 30, 98);
    }

    /// <summary>
    /// Composite strength rating for NFL team. 0-100.
    /// Weights: prestige 30%, roster 45%, coaching 25%.
    /// </summary>
    private static int ComputeNFLStrength(NFLTeam team)
    {
        float prestigeComponent = team.Prestige * 0.30f;
        float rosterComponent   = team.Roster.StarterRating * 0.45f;
        float coachComponent    = (team.Staff.HeadCoach?.Rating ?? 60) * 0.25f;

        return Math.Clamp((int)(prestigeComponent + rosterComponent + coachComponent), 35, 99);
    }

    // ── Utility: rebuild a single team (used when player changes teams) ───────

    /// <summary>
    /// Regenerate staff and roster for a single team.
    /// Used after a coaching change or when the player joins a new program.
    /// </summary>
    public void RebuildCollegeTeam(CollegeTeam team, bool isPlayerTeam)
    {
        team.IsPlayerTeam = isPlayerTeam;

        if (!isPlayerTeam)
            team.Staff  = StaffFactory.BuildCollegeStaff(_rng, team.Prestige, team.Archetype);

        team.Roster         = RosterFactory.BuildCollegeRoster(_rng, team.Prestige, team.ProgramTier);
        team.CurrentStrength = ComputeCollegeStrength(team);
    }

    public void RebuildNFLTeam(NFLTeam team, bool isPlayerTeam)
    {
        team.IsPlayerTeam = isPlayerTeam;

        if (!isPlayerTeam)
            team.Staff  = StaffFactory.BuildNFLStaff(_rng, team.Prestige, team.Archetype);

        team.Roster         = RosterFactory.BuildNFLRoster(_rng, team.Prestige, team.CapSpending);
        team.CurrentStrength = ComputeNFLStrength(team);
    }

    // ── Debug / testing ───────────────────────────────────────────────────────

    /// <summary>
    /// Build without a data directory — uses a minimal in-memory world.
    /// Useful for unit tests that don't have the JSON files available.
    /// </summary>
    public static WorldState BuildMinimal(string playerTeamId = "slippery_rock",
        bool isCollegePath = true, int year = 2025, int seed = 42)
    {
        var rng     = new Random(seed);
        var college = BuildMinimalCollegeTeams(rng, playerTeamId);
        var nfl     = BuildMinimalNFLTeams(rng);

        return new WorldState
        {
            CollegeTeams    = college,
            NFLTeams        = nfl,
            CurrentYear     = year,
            CurrentWeek     = 0,
            IsCollegeSeason = isCollegePath,
            PlayerTeamId    = playerTeamId,
            PlayerOnCollege = isCollegePath,
        };
    }

    private static List<CollegeTeam> BuildMinimalCollegeTeams(Random rng, string playerTeamId)
    {
        var teams = new List<CollegeTeam>();

        // A representative cross-section: 4 P4 elites, 4 mid-tier, 4 G5
        var templates = new[]
        {
            ("alabama",        "Alabama",       "Crimson Tide",  "SEC",       "P4_Established", 98),
            ("ohio_state",     "Ohio State",    "Buckeyes",      "Big Ten",   "P4_Established", 97),
            ("georgia",        "Georgia",       "Bulldogs",      "SEC",       "P4_Established", 96),
            ("michigan",       "Michigan",      "Wolverines",    "Big Ten",   "P4_Established", 94),
            ("clemson",        "Clemson",       "Tigers",        "ACC",       "P4_Established", 91),
            ("florida",        "Florida",       "Gators",        "SEC",       "P4_Rebuilding",  84),
            ("nc_state",       "NC State",      "Wolfpack",      "ACC",       "P4_Rebuilding",  68),
            ("iowa_state",     "Iowa State",    "Cyclones",      "Big 12",    "P4_Rebuilding",  71),
            ("boise_state",    "Boise State",   "Broncos",       "Mountain West", "G5_Upper",   72),
            ("appalachian_state","App State",   "Mountaineers",  "Sun Belt",  "G5_Upper",       65),
            ("ohio_bobcats",   "Ohio",          "Bobcats",       "MAC",       "G5_Mid",         53),
            (playerTeamId,     "Slippery Rock", "Rock",          "PSAC",      "D2",             38),
        };

        foreach (var (id, name, nick, conf, tier, prestige) in templates)
        {
            bool isPlayer = id == playerTeamId;
            var team = new CollegeTeam
            {
                Id              = id,
                Name            = name,
                Nickname        = nick,
                Conference      = conf,
                ProgramTier     = tier,
                Prestige        = prestige,
                IsPlayerTeam    = isPlayer,
                RecruitingBudget= prestige / 20,
            };

            team.Staff  = isPlayer
                ? new TeamStaff()
                : StaffFactory.BuildCollegeStaff(rng, prestige, ProgramArchetype.Steady);
            team.AD     = StaffFactory.GenerateAD(rng, prestige, AdPersonality.Moderate);
            team.Roster = RosterFactory.BuildCollegeRoster(rng, prestige, tier);
            team.CurrentStrength = Math.Clamp(prestige - 5 + rng.Next(-5, 10), 30, 98);
            teams.Add(team);
        }

        return teams;
    }

    private static List<NFLTeam> BuildMinimalNFLTeams(Random rng)
    {
        var teams = new List<NFLTeam>();
        var templates = new[]
        {
            ("kansas_city_chiefs", "Kansas City", "Chiefs",      "AFC", "AFC West",  99),
            ("san_francisco_49ers","San Francisco","49ers",       "NFC", "NFC West",  92),
            ("philadelphia_eagles","Philadelphia", "Eagles",      "NFC", "NFC East",  88),
            ("buffalo_bills",      "Buffalo",      "Bills",       "AFC", "AFC East",  90),
            ("dallas_cowboys",     "Dallas",       "Cowboys",     "NFC", "NFC East",  95),
            ("carolina_panthers",  "Carolina",     "Panthers",    "NFC", "NFC South", 65),
            ("cleveland_browns",   "Cleveland",    "Browns",      "AFC", "AFC North", 65),
            ("las_vegas_raiders",  "Las Vegas",    "Raiders",     "AFC", "AFC West",  75),
        };

        foreach (var (id, city, nick, conf, div, prestige) in templates)
        {
            var team = new NFLTeam
            {
                Id              = id,
                Name            = city,
                Nickname        = nick,
                Conference      = conf,
                Division        = div,
                Prestige        = prestige,
                MarketSize      = MarketSize.Medium,
                OwnerPersonality= OwnerPersonality.Supportive,
                CapSpending     = CapSpending.Medium,
                ScoutingReputation = prestige - 10,
            };

            team.Staff          = StaffFactory.BuildNFLStaff(rng, prestige, ProgramArchetype.Steady);
            team.ScoutingDept   = StaffFactory.GenerateScoutingDept(rng, team.ScoutingReputation);
            team.Roster         = RosterFactory.BuildNFLRoster(rng, prestige, CapSpending.Medium);
            team.CurrentStrength = Math.Clamp(prestige - 5 + rng.Next(-5, 10), 40, 99);
            teams.Add(team);
        }

        return teams;
    }
}

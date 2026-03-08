using ClimbGame.Data;

namespace ClimbGame.World;

/// <summary>
/// Generates procedural coaching staff, ADs, and scouts for any team.
/// All output is deterministic given the same RNG state.
/// </summary>
public static class StaffFactory
{
    // ── Head Coach ────────────────────────────────────────────────────────────

    public static StaffCoach GenerateHeadCoach(Random rng, int prestige, ProgramArchetype archetype)
    {
        // Higher prestige = higher-rated HC, more experience
        int baseRating = Math.Clamp(prestige - 10 + rng.Next(-8, 12), 40, 98);
        int experience = prestige switch
        {
            >= 90 => rng.Next(15, 30),    // dynasties have veteran HCs
            >= 80 => rng.Next(10, 22),
            >= 70 => rng.Next(6, 18),
            >= 60 => rng.Next(4, 14),
            _ => rng.Next(2, 10),    // rebuilds may have young HCs
        };
        int age = 35 + experience + rng.Next(-3, 8);

        // Archetype biases the personality
        var personality = GenerateHCPersonality(rng, archetype);

        return new StaffCoach
        {
            FirstName = NameBank.RandomFirst(rng),
            LastName = NameBank.RandomLast(rng),
            Role = CoachingRole.HeadCoach,
            Age = age,
            Experience = experience,
            Rating = baseRating,
            HotSeatRisk = Math.Clamp(100 - prestige + rng.Next(-10, 20), 5, 80),
            Personality = personality,
            Specialty = "Program Building",
            IsHCCandidate = false,  // they already are HC
        };
    }

    private static CoachPersonality GenerateHCPersonality(Random rng, ProgramArchetype arch)
    {
        // Weight toward archetype-appropriate styles
        var pool = arch switch
        {
            ProgramArchetype.Dynasty => new[] { CoachPersonality.Demanding, CoachPersonality.Disciplinarian },
            ProgramArchetype.Analytics => new[] { CoachPersonality.Analytical, CoachPersonality.Innovative },
            ProgramArchetype.Resurgent => new[] { CoachPersonality.Motivator, CoachPersonality.Charismatic },
            ProgramArchetype.Academic => new[] { CoachPersonality.Analytical, CoachPersonality.Conservative },
            ProgramArchetype.Resource_Rich => new[] { CoachPersonality.Demanding, CoachPersonality.Charismatic },
            ProgramArchetype.Boom_Bust => new[] { CoachPersonality.Motivator, CoachPersonality.Demanding },
            _ => (CoachPersonality[])Enum.GetValues(typeof(CoachPersonality)),
        };
        return pool[rng.Next(pool.Length)];
    }

    // ── Coordinators ──────────────────────────────────────────────────────────

    public static StaffCoach GenerateOC(Random rng, int prestige)
    {
        int rating = Math.Clamp(prestige - 15 + rng.Next(-10, 15), 35, 95);
        int experience = Math.Max(2, (prestige - 40) / 5 + rng.Next(0, 8));
        bool hcCandidate = rating >= 78 && rng.NextDouble() < 0.35;

        return new StaffCoach
        {
            FirstName = NameBank.RandomFirst(rng),
            LastName = NameBank.RandomLast(rng),
            Role = CoachingRole.OffensiveCoordinator,
            Age = 30 + experience + rng.Next(-2, 7),
            Experience = experience,
            Rating = rating,
            HotSeatRisk = Math.Clamp(90 - prestige + rng.Next(-5, 15), 5, 70),
            Personality = (CoachPersonality)rng.Next(Enum.GetValues<CoachPersonality>().Length),
            Specialty = NameBank.OffensiveSpecialties[rng.Next(NameBank.OffensiveSpecialties.Length)],
            IsHCCandidate = hcCandidate,
        };
    }

    public static StaffCoach GenerateDC(Random rng, int prestige)
    {
        int rating = Math.Clamp(prestige - 15 + rng.Next(-10, 15), 35, 95);
        int experience = Math.Max(2, (prestige - 40) / 5 + rng.Next(0, 8));
        bool hcCandidate = rating >= 78 && rng.NextDouble() < 0.30;

        return new StaffCoach
        {
            FirstName = NameBank.RandomFirst(rng),
            LastName = NameBank.RandomLast(rng),
            Role = CoachingRole.DefensiveCoordinator,
            Age = 30 + experience + rng.Next(-2, 7),
            Experience = experience,
            Rating = rating,
            HotSeatRisk = Math.Clamp(90 - prestige + rng.Next(-5, 15), 5, 70),
            Personality = (CoachPersonality)rng.Next(Enum.GetValues<CoachPersonality>().Length),
            Specialty = NameBank.DefensiveSpecialties[rng.Next(NameBank.DefensiveSpecialties.Length)],
            IsHCCandidate = hcCandidate,
        };
    }

    // ── Position Coach Pool ───────────────────────────────────────────────────

    private static readonly string[] CollegePositionCoachRoles =
    [
        "QB Coach", "RB Coach", "WR Coach", "TE Coach",
        "OL Coach", "DL Coach", "LB Coach", "DB Coach", "ST Coordinator",
    ];

    private static readonly string[] NFLPositionCoachRoles =
    [
        "QB Coach", "RB Coach", "WR Coach", "TE Coach",
        "OL Coach", "DL Coach", "LB Coach", "DB Coach",
        "Pass Rush Specialist", "ST Coordinator",
    ];

    public static List<StaffCoach> GeneratePositionCoaches(
        Random rng, int prestige, bool isNFL)
    {
        var roles = isNFL ? NFLPositionCoachRoles : CollegePositionCoachRoles;
        var coaches = new List<StaffCoach>();

        foreach (var roleName in roles)
        {
            int rating = Math.Clamp(prestige - 25 + rng.Next(-10, 20), 30, 90);
            int experience = Math.Max(1, rng.Next(1, 15));

            // Determine specialty direction
            bool isDefensive = roleName.Contains("DL") || roleName.Contains("LB")
                             || roleName.Contains("DB") || roleName.Contains("Pass Rush");
            bool isSpecialTeams = roleName.Contains("ST");

            string specialty = isSpecialTeams
                ? NameBank.SpecialTeamsSpecialties[rng.Next(NameBank.SpecialTeamsSpecialties.Length)]
                : isDefensive
                    ? NameBank.DefensiveSpecialties[rng.Next(NameBank.DefensiveSpecialties.Length)]
                    : NameBank.OffensiveSpecialties[rng.Next(NameBank.OffensiveSpecialties.Length)];

            coaches.Add(new StaffCoach
            {
                FirstName = NameBank.RandomFirst(rng),
                LastName = NameBank.RandomLast(rng),
                Role = isNFL ? CoachingRole.NFLPositionCoach : CoachingRole.PositionCoach,
                Age = 26 + experience + rng.Next(-2, 8),
                Experience = experience,
                Rating = rating,
                HotSeatRisk = 30,   // position coaches rarely get fired mid-season
                Personality = (CoachPersonality)rng.Next(Enum.GetValues<CoachPersonality>().Length),
                Specialty = specialty,
                IsHCCandidate = rating >= 82 && rng.NextDouble() < 0.15,
            });
        }

        return coaches;
    }

    // ── Athletic Director ─────────────────────────────────────────────────────

    public static AthleticDirector GenerateAD(Random rng, int prestige, AdPersonality personality)
    {
        // AD's job security roughly tracks HC job security but is more stable
        int jobSecurity = Math.Clamp(prestige / 2 + 20 + rng.Next(-10, 15), 30, 90);

        // Personality maps to expectation/patience ranges
        int expectation = personality switch
        {
            AdPersonality.Demanding => rng.Next(75, 95),
            AdPersonality.Impatient => rng.Next(70, 90),
            AdPersonality.Moderate => rng.Next(45, 70),
            AdPersonality.Supportive => rng.Next(35, 60),
            AdPersonality.Patient => rng.Next(25, 50),
            _ => rng.Next(40, 70),
        };

        int patience = personality switch
        {
            AdPersonality.Patient => rng.Next(70, 95),
            AdPersonality.Supportive => rng.Next(55, 80),
            AdPersonality.Moderate => rng.Next(40, 65),
            AdPersonality.Demanding => rng.Next(25, 55),
            AdPersonality.Impatient => rng.Next(10, 35),
            _ => rng.Next(35, 65),
        };

        string pressureThreshold = expectation switch
        {
            >= 80 => "High",
            >= 55 => "Moderate",
            _ => "Low",
        };

        return new AthleticDirector
        {
            FirstName = NameBank.RandomFirst(rng),
            LastName = NameBank.RandomLast(rng),
            Personality = personality,
            JobSecurity = jobSecurity,
            Expectation = expectation,
            Patience = patience,
            FocusesOnRevenue = prestige >= 75 && rng.NextDouble() < 0.4,
            FocusesOnCulture = personality == AdPersonality.Patient
                                  || personality == AdPersonality.Supportive,
            PressureThreshold = pressureThreshold,
        };
    }

    // ── Scouting Department (NFL) ─────────────────────────────────────────────

    public static ScoutingDept GenerateScoutingDept(Random rng, int scoutingReputation)
    {
        int numScouts = 3 + (scoutingReputation / 30);   // 3-6 scouts
        int budget = Math.Clamp(scoutingReputation / 20, 1, 5);
        int deptRating = Math.Clamp(scoutingReputation + rng.Next(-8, 8), 40, 98);
        var scouts = new List<Scout>();

        for (int i = 0; i < numScouts; i++)
        {
            scouts.Add(new Scout
            {
                Name = NameBank.RandomName(rng),
                Specialty = NameBank.ScoutingSpecialties[rng.Next(NameBank.ScoutingSpecialties.Length)],
                Rating = Math.Clamp(scoutingReputation + rng.Next(-15, 15), 35, 97),
                Experience = rng.Next(2, 20),
            });
        }

        return new ScoutingDept
        {
            Scouts = scouts,
            Budget = budget,
            Rating = deptRating,
        };
    }

    // ── Full staff assembly ───────────────────────────────────────────────────

    /// <summary>
    /// Assemble a complete TeamStaff for a college program.
    /// </summary>
    public static TeamStaff BuildCollegeStaff(Random rng, int prestige, ProgramArchetype archetype)
    {
        return new TeamStaff
        {
            HeadCoach = GenerateHeadCoach(rng, prestige, archetype),
            OffCoordinator = GenerateOC(rng, prestige),
            DefCoordinator = GenerateDC(rng, prestige),
            PositionCoaches = GeneratePositionCoaches(rng, prestige, isNFL: false),
        };
    }

    /// <summary>
    /// Assemble a complete TeamStaff for an NFL franchise.
    /// </summary>
    public static TeamStaff BuildNFLStaff(Random rng, int prestige, ProgramArchetype archetype)
    {
        var hc = GenerateHeadCoach(rng, prestige, archetype);
        // NFL coordinators are named differently
        var oc = GenerateOC(rng, prestige);
        oc.Role = CoachingRole.NFLCoordinator;
        var dc = GenerateDC(rng, prestige);
        dc.Role = CoachingRole.NFLCoordinator;

        return new TeamStaff
        {
            HeadCoach = hc,
            OffCoordinator = oc,
            DefCoordinator = dc,
            PositionCoaches = GeneratePositionCoaches(rng, prestige, isNFL: true),
        };
    }
    
    /// <summary>
    /// Generate a replacement NFL head coach (used by WorldSim after a firing).
    /// </summary>
    public static StaffCoach GenerateNFLHeadCoach(Random rng, int prestige, ProgramArchetype archetype)
    {
        var hc  = GenerateHeadCoach(rng, prestige, archetype);
        hc.Role = CoachingRole.NFLHeadCoach;
        return hc;
    }
}

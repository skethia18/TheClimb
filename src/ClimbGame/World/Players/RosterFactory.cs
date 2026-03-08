namespace ClimbGame.World;

/// <summary>
/// Generates a full roster of players for any team.
/// College: 85 scholarship players. NFL: 53-man roster.
/// Player quality scales with team prestige and tier.
/// </summary>
public static class RosterFactory
{
    // ── Position groupings ────────────────────────────────────────────────────

    private static readonly string[] CollegePositions =
    [
        // Offense (27 players on a typical depth chart)
        "QB", "QB",
        "RB", "RB", "RB",
        "WR", "WR", "WR", "WR", "WR",
        "TE", "TE",
        "OT", "OT", "OT", "OT",
        "OG", "OG", "OG", "OG",
        "C",  "C",
        // Defense (27 players)
        "DE", "DE", "DE",
        "DT", "DT", "DT",
        "LB", "LB", "LB", "LB", "LB",
        "CB", "CB", "CB", "CB",
        "S",  "S",  "S",
        // Special Teams + extra
        "K", "P", "LS",
        // Depth fillers
        "QB", "RB", "WR", "WR", "TE", "OT", "OG",
        "DE", "DT", "LB", "CB", "S",
        "RB", "WR", "QB",
    ];

    private static readonly string[] NFLPositions =
    [
        // Offense
        "QB", "QB",
        "RB", "RB", "FB",
        "WR", "WR", "WR", "WR",
        "TE", "TE",
        "OT", "OT", "OT",
        "OG", "OG", "OG",
        "C",  "C",
        // Defense
        "DE", "DE", "DE",
        "DT", "DT", "DT",
        "LB", "LB", "LB", "LB",
        "CB", "CB", "CB",
        "S",  "S",  "S",
        // Special teams
        "K", "P", "LS",
        // Reserves
        "QB", "RB", "WR", "WR", "TE",
        "OT", "OG", "DE", "DT", "LB", "CB", "S",
    ];

    // Positions that are most impactful for strength calculation
    private static readonly string[] KeyCollegePositions  = ["QB", "OT", "WR", "DE", "LB", "CB"];
    private static readonly string[] KeyNFLPositions      = ["QB", "OT", "WR", "DE", "LB", "CB", "S"];

    // ── College roster generation ──────────────────────────────────────────────

    /// <summary>
    /// Generate an 85-player college roster. Player ratings are tied to team prestige.
    /// </summary>
    public static Roster BuildCollegeRoster(Random rng, int prestige, string tier)
    {
        var positions   = PadToCount(CollegePositions.ToList(), 85, rng);
        var players     = new List<Player>();

        // Prestige determines the mean rating of starters
        float meanRating    = 40f + (prestige - 35f) * 0.65f;   // ~40-68 for 35-99 prestige
        float starterSpread = 12f;
        float backupSpread  = 18f;

        // Elite programs get higher talent ceiling
        float ceiling = tier switch
        {
            "P4_Established"    => 96f,
            "P4_Rebuilding"     => 88f,
            "G5_Upper"          => 80f,
            "G5_Mid"            => 74f,
            "G5_Lower"          => 68f,
            _                   => 78f,
        };

        int starterCount = 22;  // two-platoon starters

        for (int i = 0; i < positions.Count; i++)
        {
            bool isStarter  = i < starterCount;
            float spread    = isStarter ? starterSpread : backupSpread;

            float rawRating = isStarter
                ? NormalSample(rng, meanRating, spread)
                : NormalSample(rng, meanRating - 12f, spread);

            int rating  = Math.Clamp((int)rawRating, 30, (int)ceiling);
            int year    = rng.Next(1, 5);
            int stars   = RatingToStars(rating, prestige);

            players.Add(new Player
            {
                Name        = NameBank.RandomName(rng),
                Position    = positions[i],
                Year        = year,
                Rating      = rating,
                Stars       = stars,
                IsStarter   = isStarter,
                DraftGrade  = rating >= 82 ? rng.Next(60, 98) : rng.Next(20, 65),
            });
        }

        return BuildRosterStats(players);
    }

    // ── NFL roster generation ──────────────────────────────────────────────────

    /// <summary>
    /// Generate a 53-man NFL roster. Quality correlates with prestige and cap spending.
    /// </summary>
    public static Roster BuildNFLRoster(Random rng, int prestige, CapSpending cap)
    {
        var positions = PadToCount(NFLPositions.ToList(), 53, rng);
        var players   = new List<Player>();

        float capBonus = cap switch
        {
            CapSpending.High    =>  6f,
            CapSpending.Medium  =>  0f,
            CapSpending.Low     => -8f,
            _                   =>  0f,
        };

        float meanRating = 52f + (prestige - 50f) * 0.5f + capBonus;  // ~45-85
        float ceiling    = Math.Min(99f, 72f + prestige * 0.25f + capBonus);

        int starterCount = 22;

        for (int i = 0; i < positions.Count; i++)
        {
            bool isStarter  = i < starterCount;
            float spread    = isStarter ? 10f : 14f;

            float rawRating = isStarter
                ? NormalSample(rng, meanRating, spread)
                : NormalSample(rng, meanRating - 10f, spread);

            int year   = 1 + rng.Next(0, 14);   // NFL experience years
            int rating = Math.Clamp((int)rawRating, 40, (int)ceiling);

            players.Add(new Player
            {
                Name        = NameBank.RandomName(rng),
                Position    = positions[i],
                Year        = year,
                Rating      = rating,
                Stars       = 0,     // no stars in NFL
                IsStarter   = isStarter,
                DraftGrade  = 0,
            });
        }

        return BuildRosterStats(players);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Roster BuildRosterStats(List<Player> players)
    {
        float avgStarter = players.Where(p => p.IsStarter).Average(p => (float)p.Rating);
        float avgAll     = players.Average(p => (float)p.Rating);

        int olRating  = UnitRating(players, "OT", "OG", "C");
        int skillRating = UnitRating(players, "QB", "WR", "RB", "TE");
        int dlRating  = UnitRating(players, "DE", "DT");
        int lbRating  = UnitRating(players, "LB");
        int dbRating  = UnitRating(players, "CB", "S");
        int stRating  = UnitRating(players, "K", "P");

        return new Roster
        {
            Players         = players,
            StarterRating   = (int)avgStarter,
            Depth           = (int)(avgAll * 0.9f),
            OffenseLine     = olRating,
            SkillPlayers    = skillRating,
            DefenseFront    = dlRating,
            SecondaryRating = (dbRating + lbRating) / 2,
            SpecialTeams    = stRating,
        };
    }

    private static int UnitRating(List<Player> players, params string[] positions)
    {
        var unit = players.Where(p => positions.Contains(p.Position)).ToList();
        return unit.Count == 0 ? 60 : (int)unit.Average(p => (float)p.Rating);
    }

    private static int RatingToStars(int rating, int prestige)
    {
        // Normalize rating within program context
        if (rating >= 88) return 5;
        if (rating >= 80) return 4;
        if (rating >= 72) return 3;
        if (rating >= 62) return 2;
        return 1;
    }

    private static List<string> PadToCount(List<string> positions, int target, Random rng)
    {
        var result = new List<string>(positions);
        // Pad with the most needed backup positions
        string[] backupPool = ["WR", "RB", "DE", "CB", "LB", "OT", "DT"];
        while (result.Count < target)
            result.Add(backupPool[rng.Next(backupPool.Length)]);
        return result.Take(target).ToList();
    }

    /// <summary>
    /// Box-Muller normal distribution sample.
    /// </summary>
    private static float NormalSample(Random rng, float mean, float stdDev)
    {
        double u1   = 1.0 - rng.NextDouble();
        double u2   = 1.0 - rng.NextDouble();
        double z    = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        return (float)(mean + stdDev * z);
    }
}

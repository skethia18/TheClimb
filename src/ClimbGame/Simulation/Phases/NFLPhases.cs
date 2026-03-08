using ClimbGame.Simulation;
using ClimbGame.Simulation.StateMachine;

namespace ClimbGame.Simulation.Phases;

// ── NFL Combine ───────────────────────────────────────────────────────────────

public class NFLCombinePhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLCombine;

    protected override int GetActionPoints(SeasonContext ctx) => 3;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.February;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new NFLFreeAgencyPhase();
}

// ── NFL Free Agency ───────────────────────────────────────────────────────────

public class NFLFreeAgencyPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLFreeAgency;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.March;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);
        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.StaffNews,
            Headline = "Free agency reshapes rosters",
            Detail   = "Key position changes across the league may affect your depth chart.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new NFLDraftPhase();
}

// ── NFL Draft ─────────────────────────────────────────────────────────────────

public class NFLDraftPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLDraft;

    protected override int GetActionPoints(SeasonContext ctx) => 3;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.April;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new OTAsPhase();
}

// ── OTAs ──────────────────────────────────────────────────────────────────────

public class OTAsPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.OTAs;

    protected override int GetActionPoints(SeasonContext ctx) => 3;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.May;
    }

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        if (ctx.WeekInPhase >= 4) ctx.CurrentMonth = CalendarMonth.June;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);
        // OTAs build cohesion
        ctx.UnitCohesion = Math.Clamp(ctx.UnitCohesion + 2, 0, 100);
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 5;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new MandatoryMinicampPhase();
}

// ── Mandatory Minicamp ────────────────────────────────────────────────────────

public class MandatoryMinicampPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.MandatoryMinicamp;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.June;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new NFLTrainingCampPhase();
}

// ── NFL Training Camp ─────────────────────────────────────────────────────────

public class NFLTrainingCampPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLTrainingCamp;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth        = CalendarMonth.July;
        ctx.DepthChartStability = 85;
    }

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        if (ctx.WeekInPhase >= 3) ctx.CurrentMonth = CalendarMonth.August;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);

        float injuryChance = 0.07f + ctx.TeamFatigue * 0.002f;
        if (_rng.NextSingle() < injuryChance)
        {
            ctx.DepthChartStability = Math.Clamp(
                ctx.DepthChartStability - 6, 0, 100);
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.Injury,
                Headline = "Training camp injury",
                Detail   = "A player is day-to-day. Depth chart adjusted.",
            });
        }
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 3;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new NFLPreseasonPhase();
}

// ── NFL Preseason ─────────────────────────────────────────────────────────────

public class NFLPreseasonPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLPreseason;
    private int _gamesPlayed;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.August;
        _gamesPlayed     = 0;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = $"Preseason Opponent {_gamesPlayed + 1}",
            OpponentRating = new Random().Next(40, 70),
            IsHome         = _gamesPlayed % 2 == 0,
            MatchupContext = "Preseason — evaluating depth",
        };

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);
        _gamesPlayed++;
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => _gamesPlayed >= 4;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new NFLRegularSeasonPhase();
}

// ── NFL Regular Season ────────────────────────────────────────────────────────

public class NFLRegularSeasonPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLRegularSeason;
    private readonly int _byeWeek;

    public NFLRegularSeasonPhase(int byeWeek = 9) : base()
        => _byeWeek = byeWeek;

    private static readonly CalendarMonth[] _months =
    {
        CalendarMonth.September, CalendarMonth.September,
        CalendarMonth.September, CalendarMonth.September,
        CalendarMonth.October,   CalendarMonth.October,
        CalendarMonth.October,   CalendarMonth.October,
        CalendarMonth.November,  CalendarMonth.November,
        CalendarMonth.November,  CalendarMonth.November,
        CalendarMonth.December,  CalendarMonth.December,
        CalendarMonth.December,  CalendarMonth.December,
        CalendarMonth.January,   CalendarMonth.January,
    };

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.September;

        if (ctx.UpcomingOpponents.Count == 0)
            PopulateOpponents(ctx);
    }

    protected override int GetActionPoints(SeasonContext ctx)
        => ctx.WeekInPhase == _byeWeek ? 5 : 2;

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        int idx = Math.Min(ctx.WeekInPhase - 1, _months.Length - 1);
        ctx.CurrentMonth = _months[idx];
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx)
    {
        if (ctx.WeekInPhase == _byeWeek) return null; // bye week

        var opp = DequeueOpponent(ctx);
        if (opp == null) return null;

        return new GameWeekData
        {
            Opponent       = opp.Name,
            OpponentRating = opp.Rating,
            IsHome         = opp.IsHome,
            IsConference   = opp.IsConference,
            IsRivalry      = opp.IsRivalry,
            MatchupContext = opp.MatchupNote ?? "",
        };
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        bool isBye = ctx.WeekInPhase == _byeWeek;

        var snap = base.Tick(ctx, decision);

        if (isBye)
        {
            ctx.TeamMorale  = Math.Clamp(ctx.TeamMorale  + 6, 0, 100);
            ctx.TeamFatigue = Math.Clamp(ctx.TeamFatigue - 12, 0, 100);
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.PersonalMilestone,
                Headline = "Bye week",
                Detail   = "Extra rest and install time. Make it count.",
            });
        }

        if (ctx.ConsecutiveLosses >= 3)
        {
            ctx.PressureLevel = Math.Clamp(ctx.PressureLevel + 10, 0, 100);
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.MediaStory,
                Headline = $"{ctx.ConsecutiveLosses}-game skid — questions mounting",
                Detail   = "Local media is running hot take pieces. HC is staying quiet for now.",
            });
        }

        return snap;
    }

    public override bool IsComplete(SeasonContext ctx)
        => ctx.WeekInPhase >= 18 || ctx.UpcomingOpponents.Count == 0;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        // Determine playoff fate
        bool madePlayoffs = ctx.Wins >= 10 || (ctx.Wins >= 9 && ctx.ConferenceWins >= 5);
        ctx.MadeNFLPlayoffs = madePlayoffs;

        return madePlayoffs
            ? new NFLWildCardPhase()
            : new StaffCarouselPhase(isCollege: false);
    }

    private static void PopulateOpponents(SeasonContext ctx)
    {
        var rng  = new Random(ctx.Year + ctx.ProgramName.GetHashCode());
        int tier = 55; // NFL is more competitive on average

        string[] divRivals = { "Division Rival A", "Division Rival B", "Division Rival C" };
        string[] confFoes  = { "Conference Foe A", "Conference Foe B", "Conference Foe C",
                               "Conference Foe D", "Conference Foe E" };
        string[] afcFoes   = { "AFC Opponent A", "AFC Opponent B", "AFC Opponent C" };
        string[] nfcFoes   = { "NFC Opponent A", "NFC Opponent B", "NFC Opponent C" };

        var schedule = new List<ScheduledOpponent>();

        // 6 division games (home and away vs 3 rivals)
        foreach (var rival in divRivals)
        {
            schedule.Add(new ScheduledOpponent
            {
                Name = rival, Rating = rng.Next(tier - 5, tier + 25),
                IsHome = true, IsConference = true, IsRivalry = true,
                MatchupNote = "Division game",
            });
            schedule.Add(new ScheduledOpponent
            {
                Name = rival, Rating = rng.Next(tier - 5, tier + 25),
                IsHome = false, IsConference = true, IsRivalry = true,
                MatchupNote = "Division rematch",
            });
        }

        // Conference games
        foreach (var foe in confFoes)
            schedule.Add(new ScheduledOpponent
            {
                Name = foe, Rating = rng.Next(tier - 10, tier + 30),
                IsHome = rng.Next(2) == 0, IsConference = true,
            });

        // Cross-conference
        foreach (var foe in afcFoes.Concat(nfcFoes))
            schedule.Add(new ScheduledOpponent
            {
                Name = foe, Rating = rng.Next(tier - 15, tier + 30),
                IsHome = rng.Next(2) == 0,
            });

        // Shuffle and enqueue
        schedule = schedule.OrderBy(_ => rng.Next()).Take(18).ToList();
        foreach (var opp in schedule)
            ctx.UpcomingOpponents.Enqueue(opp);
    }
}

// ── NFL Playoffs ──────────────────────────────────────────────────────────────

public class NFLWildCardPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLWildCard;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.January;
        ctx.Year++;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = "Wild Card Opponent",
            OpponentRating = new Random(ctx.Year).Next(65, 88),
            IsHome         = ctx.Wins >= 13,
            IsPostseason   = true,
            MatchupContext = "Win or go home",
        };

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        bool won = ctx.History.LastOrDefault()?.GameResult?.Win ?? false;
        return won
            ? new NFLDivisionalPhase()
            : new StaffCarouselPhase(isCollege: false);
    }
}

public class NFLDivisionalPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLDivisional;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.January;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = "Divisional Opponent",
            OpponentRating = new Random(ctx.Year + 1).Next(72, 93),
            IsHome         = false,
            IsPostseason   = true,
        };

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        bool won = ctx.History.LastOrDefault()?.GameResult?.Win ?? false;
        return won
            ? new NFLChampionshipPhase()
            : new StaffCarouselPhase(isCollege: false);
    }
}

public class NFLChampionshipPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NFLChampionship;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.January;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = "Conference Championship Opponent",
            OpponentRating = new Random(ctx.Year + 2).Next(78, 97),
            IsHome         = false,
            IsPostseason   = true,
            MatchupContext = "Super Bowl on the line",
        };

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        bool won = ctx.History.LastOrDefault()?.GameResult?.Win ?? false;
        return won
            ? new SuperBowlPhase()
            : new StaffCarouselPhase(isCollege: false);
    }
}

public class SuperBowlPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.SuperBowl;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.February;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = "Super Bowl Opponent",
            OpponentRating = new Random(ctx.Year + 3).Next(82, 99),
            IsHome         = false,
            IsPostseason   = true,
            MatchupContext = "Super Bowl",
        };

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var  snap = base.Tick(ctx, decision);
        bool won  = snap.GameResult?.Win ?? false;

        ctx.SeasonReputation += won ? 30 : 15;
        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.PersonalMilestone,
            Headline = won ? "SUPER BOWL CHAMPIONS" : "Super Bowl loss",
            Detail   = won
                ? "The phone will not stop ringing."
                : "Heartbreaking. The offseason starts now.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new StaffCarouselPhase(isCollege: false);
}

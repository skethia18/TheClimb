using ClimbGame.Simulation;
using ClimbGame.Simulation.StateMachine;
using ClimbGame.Data;

namespace ClimbGame.Simulation.Phases;

// ── College Regular Season ────────────────────────────────────────────────────

public class CollegeRegularSeasonPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.CollegeRegularSeason;

    private static readonly CalendarMonth[] _months =
    {
        CalendarMonth.September, CalendarMonth.September,
        CalendarMonth.September, CalendarMonth.September,
        CalendarMonth.October,   CalendarMonth.October,
        CalendarMonth.October,   CalendarMonth.October,
        CalendarMonth.November,  CalendarMonth.November,
        CalendarMonth.November,
    };

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.September;

        // Build opponent queue if empty
        if (ctx.UpcomingOpponents.Count == 0)
            PopulateOpponents(ctx);
    }

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        int idx = Math.Min(ctx.WeekInPhase - 1, _months.Length - 1);
        ctx.CurrentMonth = _months[idx];
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx)
    {
        var opp = DequeueOpponent(ctx);
        if (opp == null) return null;

        // Last 2 weeks of November = rivalry week
        bool isRivalry = ctx.WeekInPhase >= 10;
        string note = ctx.WeekInPhase == 1  ? "Season opener" :
                      isRivalry             ? "Rivalry Week" :
                      ctx.IsOnLosingStreak(3) ? "Must-win — fanbase restless" :
                      ctx.IsOnWinStreak(4)    ? "Momentum game" : "";

        return new GameWeekData
        {
            Opponent       = opp.Name,
            OpponentRating = opp.Rating,
            IsHome         = opp.IsHome,
            IsConference   = opp.IsConference,
            IsRivalry      = isRivalry || opp.IsRivalry,
            MatchupContext = note,
        };
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);

        // Pressure escalates on losing streaks
        if (ctx.ConsecutiveLosses >= 3)
        {
            ctx.PressureLevel = Math.Clamp(ctx.PressureLevel + 8, 0, 100);
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.MediaStory,
                Headline = $"{ctx.ConsecutiveLosses}-game skid draws questions",
                Detail   = "Fan forums are calling for changes. The HC is fielding calls.",
            });
        }

        // Job security check — if on hot seat, boss conversation fires
        if (ctx.JobSecurity < 25 && ctx.WeekInPhase % 3 == 0)
        {
            snap.Events.Add(new LiveEvent
            {
                Type             = LiveEventType.BossConversation,
                Headline         = "The coordinator wants a word",
                Detail           = "Your unit's performance has been noticed. Expectations are clear.",
                RequiresDecision = false,
            });
        }

        return snap;
    }

    public override bool IsComplete(SeasonContext ctx)
        // 11 regular season weeks + rivalry week handled inline
        => ctx.WeekInPhase >= 12 || ctx.UpcomingOpponents.Count == 0;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        // Branch based on record
        if (ctx.WonConference || (ctx.ConferenceWins >= 6 && ctx.Wins >= 9))
            return new CollegeConferenceChampPhase();

        if (ctx.BowlEligible)
            return new BowlSelectionPhase();

        // Missed a bowl — short dead period then carousel
        return new EarlySigningPeriodPhase();
    }

    private static void PopulateOpponents(SeasonContext ctx)
    {
        var rng = new Random(ctx.Year + ctx.ProgramName.GetHashCode());

        // Tier-appropriate opponent ratings
        int baseTier = ctx.Coach.StartingRole == CoachingRole.GraduateAssistant ? 35 : 55;

        // Week 1 — FCS or weak OOC
        ctx.UpcomingOpponents.Enqueue(new ScheduledOpponent
        {
            Name = "FCS Opponent", Rating = rng.Next(15, 30),
            IsHome = true, IsConference = false,
        });

        // Weeks 2-3 — OOC
        ctx.UpcomingOpponents.Enqueue(new ScheduledOpponent
        {
            Name = "Non-Conference A", Rating = rng.Next(baseTier - 10, baseTier + 10),
            IsHome = rng.Next(2) == 0, IsConference = false,
        });
        ctx.UpcomingOpponents.Enqueue(new ScheduledOpponent
        {
            Name = "Non-Conference B", Rating = rng.Next(baseTier - 10, baseTier + 15),
            IsHome = rng.Next(2) == 0, IsConference = false,
        });

        // Weeks 4-10 — conference
        string[] confNames =
        {
            "Conference Foe A", "Conference Foe B", "Conference Foe C",
            "Conference Foe D", "Conference Foe E", "Conference Foe F",
            "Conference Foe G",
        };
        bool home = true;
        foreach (var name in confNames)
        {
            ctx.UpcomingOpponents.Enqueue(new ScheduledOpponent
            {
                Name = name, Rating = rng.Next(baseTier - 5, baseTier + 25),
                IsHome = home, IsConference = true,
            });
            home = !home;
        }

        // Week 11-12 — rivalry
        ctx.UpcomingOpponents.Enqueue(new ScheduledOpponent
        {
            Name = "The Rival", Rating = rng.Next(baseTier, baseTier + 30),
            IsHome = rng.Next(2) == 0, IsConference = true, IsRivalry = true,
        });
    }
}

// ── Early Signing Period ──────────────────────────────────────────────────────

public class EarlySigningPeriodPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.EarlySigningPeriod;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);
        int commits = new Random().Next(1, 4);
        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.RecruitUpdate,
            Headline = $"{commits} recruit(s) signed in the early period",
            Detail   = commits >= 3
                ? "Strong class taking shape."
                : "Solid start — more work to do in February.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new StaffCarouselPhase(isCollege: true);
}

// ── Conference Championship ───────────────────────────────────────────────────

public class CollegeConferenceChampPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.ConferenceChampionship;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = "Conference Championship Opponent",
            OpponentRating = new Random(ctx.Year).Next(65, 95),
            IsHome         = false,
            IsConference   = true,
            IsPostseason   = true,
            MatchupContext = "Winner earns a CFP bid",
        };

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap   = base.Tick(ctx, decision);
        bool won   = snap.GameResult?.Win ?? false;
        ctx.WonConference = won;

        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.ConferenceStanding,
            Headline = won
                ? "Conference Champions — CFP bid incoming"
                : "Conference Championship loss — bowl game awaits",
            Detail   = won
                ? "The bracket will be announced Sunday."
                : "The team stays competitive for a bowl slot.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
    {
        if (ctx.WonConference && ctx.Wins >= 11)
            return new CFPPhase();
        return new BowlSelectionPhase();
    }
}

// ── Bowl Selection ────────────────────────────────────────────────────────────

public class BowlSelectionPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.BowlSelection;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var  snap     = base.Tick(ctx, decision);
        var  rng      = new Random(ctx.Year + ctx.Wins);
        int  oppRating = rng.Next(
            Math.Max(20, ctx.Wins * 6 - 10),
            Math.Min(90, ctx.Wins * 6 + 15));

        string[] bowlNames =
        {
            "Heart of Dallas Bowl", "Arizona Bowl", "Frisco Bowl",
            "New Mexico Bowl", "Camellia Bowl", "Famous Idaho Potato Bowl",
        };
        string bowl = bowlNames[rng.Next(bowlNames.Length)];
        ctx.BowlOpponent = $"Bowl Opponent ({oppRating} rating)";
        ctx.BowlAssigned = true;

        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.ConferenceStanding,
            Headline = $"Bowl assignment: {bowl}",
            Detail   = $"Opponent rating: {oppRating}. Prep begins immediately.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new BowlPrepPhase();
}

// ── Bowl Prep ─────────────────────────────────────────────────────────────────

public class BowlPrepPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.BowlPrep;

    protected override int GetActionPoints(SeasonContext ctx) => 3;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
        // Morale bump — team is excited to be bowl eligible
        ctx.TeamMorale = Math.Clamp(ctx.TeamMorale + 8, 0, 100);
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new BowlGamePhase();
}

// ── Bowl Game ─────────────────────────────────────────────────────────────────

public class BowlGamePhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.BowlGame;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx) =>
        new GameWeekData
        {
            Opponent       = ctx.BowlOpponent ?? "Bowl Opponent",
            OpponentRating = new Random(ctx.Year + 1).Next(45, 80),
            IsHome         = false,
            IsPostseason   = true,
            MatchupContext = "Bowl game — season finale",
        };

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);
        bool won = snap.GameResult?.Win ?? false;

        ctx.SeasonReputation += won ? 8 : 2;
        snap.Events.Add(new LiveEvent
        {
            Type     = LiveEventType.PersonalMilestone,
            Headline = won ? "Bowl Win — strong finish" : "Bowl Loss — season ends",
            Detail   = won
                ? $"Final record: {ctx.Wins}-{ctx.Losses}. Offseason begins with momentum."
                : $"Final record: {ctx.Wins}-{ctx.Losses}. Offseason begins with lessons.",
        });
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new EarlySigningPeriodPhase();
}

// ── CFP ───────────────────────────────────────────────────────────────────────

public class CFPPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.CollegePlayoff;
    private int _roundsPlayed;
    private int _roundsTotal = 4; // CFP 12-team: quarterfinal, semifinal, championship

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.December;
        ctx.MadeCFP      = true;
    }

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        if (_roundsPlayed >= 2) ctx.CurrentMonth = CalendarMonth.January;
    }

    protected override GameWeekData? GetScheduledGame(SeasonContext ctx)
    {
        string[] rounds = { "First Round", "Quarterfinal", "Semifinal", "CFP Championship" };
        string round    = rounds[Math.Min(_roundsPlayed, rounds.Length - 1)];
        return new GameWeekData
        {
            Opponent       = $"{round} Opponent",
            OpponentRating = Math.Min(95, 72 + _roundsPlayed * 8),
            IsHome         = false,
            IsPostseason   = true,
            MatchupContext = round,
        };
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var  snap = base.Tick(ctx, decision);
        bool won  = snap.GameResult?.Win ?? false;
        _roundsPlayed++;

        if (!won)
        {
            ctx.SeasonReputation += 10 + _roundsPlayed * 3;
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.PersonalMilestone,
                Headline = $"CFP run ends in round {_roundsPlayed}",
                Detail   = "Historic season. The carousel will be busy.",
            });
        }
        else if (_roundsPlayed == _roundsTotal)
        {
            ctx.WonChampionship  = true;
            ctx.SeasonReputation += 25;
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.PersonalMilestone,
                Headline = "NATIONAL CHAMPIONS",
                Detail   = "The phone will ring all January.",
            });
        }

        return snap;
    }

    public override bool IsComplete(SeasonContext ctx)
        => _roundsPlayed >= _roundsTotal
        || (ctx.History.Count > 0 && !(ctx.History.Last().GameResult?.Win ?? true));

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new EarlySigningPeriodPhase();
}

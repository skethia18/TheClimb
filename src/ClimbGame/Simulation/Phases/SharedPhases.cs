using ClimbGame.Simulation;
using ClimbGame.Simulation.StateMachine;

namespace ClimbGame.Simulation.Phases;

// ── Staff Carousel ────────────────────────────────────────────────────────────

public class StaffCarouselPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.StaffCarousel;
    private readonly bool _isCollege;

    public StaffCarouselPhase(bool isCollege) : base() => _isCollege = isCollege;

    protected override int GetActionPoints(SeasonContext ctx) => 5;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.January;
        // Pressure resets at year start
        ctx.PressureLevel = Math.Clamp(ctx.PressureLevel - 20, 0, 100);
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new ContractNegotiationPhase(_isCollege);
}

// ── Contract Negotiation ──────────────────────────────────────────────────────

public class ContractNegotiationPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.ContractNegotiation;
    private readonly bool _isCollege;

    public ContractNegotiationPhase(bool isCollege) : base() => _isCollege = isCollege;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.February;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 1;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => _isCollege
            ? new NationalSigningDayPhase()
            : (IPhaseNode)new NFLCombinePhase();
}

// ── National Signing Day (college only) ───────────────────────────────────────

public class NationalSigningDayPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.NationalSigningDay;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.February;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new SpringPracticePhase();
}

// ── Spring Practice (college only) ────────────────────────────────────────────

public class SpringPracticePhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.SpringPractice;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.March;
    }

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        if (ctx.WeekInPhase == 3) ctx.CurrentMonth = CalendarMonth.April;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 4;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new DeadPeriodPhase();
}

// ── Dead Period ───────────────────────────────────────────────────────────────

public class DeadPeriodPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.DeadPeriod;

    protected override int GetActionPoints(SeasonContext ctx) => 4;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.May;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new SummerConditioningPhase();
}

// ── Summer Conditioning ───────────────────────────────────────────────────────

public class SummerConditioningPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.SummerConditioning;

    protected override int GetActionPoints(SeasonContext ctx) => 3;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth = CalendarMonth.June;
    }

    protected override void AdvanceMonth(SeasonContext ctx)
    {
        if (ctx.WeekInPhase == 4) ctx.CurrentMonth = CalendarMonth.July;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 6;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => new FallCampPhase();
}

// ── Fall Camp ─────────────────────────────────────────────────────────────────

public class FallCampPhase : PhaseNodeBase
{
    public override SeasonPhase Phase => SeasonPhase.FallCamp;

    protected override int GetActionPoints(SeasonContext ctx) => 2;

    public override void OnEnter(SeasonContext ctx)
    {
        base.OnEnter(ctx);
        ctx.CurrentMonth  = CalendarMonth.August;
        ctx.UnitCohesion  = Math.Clamp(ctx.UnitCohesion  + 5, 0, 100);
        ctx.DepthChartStability = 80;
    }

    public override WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        var snap = base.Tick(ctx, decision);

        // Injury risk — higher fatigue = higher chance
        float injuryChance = 0.08f + ctx.TeamFatigue * 0.002f;
        if (_rng.NextSingle() < injuryChance)
        {
            ctx.DepthChartStability = Math.Clamp(
                ctx.DepthChartStability - 8, 0, 100);
            snap.Events.Add(new LiveEvent
            {
                Type     = LiveEventType.Injury,
                Headline = "Camp injury reported",
                Detail   = "A player left practice early. Depth chart may shift.",
            });
        }
        return snap;
    }

    public override bool IsComplete(SeasonContext ctx) => ctx.WeekInPhase >= 2;

    public override IPhaseNode? GetNextPhase(SeasonContext ctx)
        => ctx.IsCollegePath
            ? new CollegeRegularSeasonPhase()
            : (IPhaseNode)new NFLPreseasonPhase();
}

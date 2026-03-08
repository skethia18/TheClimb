using ClimbGame.Simulation;
using ClimbGame.Simulation.StateMachine;

namespace ClimbGame.Simulation.Phases;

/// <summary>
/// Base class for all phase nodes.
/// Handles week counting, game simulation, action effects,
/// and passive ticks. Subclasses override transition logic.
/// </summary>
public abstract class PhaseNodeBase : IPhaseNode
{
    public abstract SeasonPhase Phase { get; }

    protected readonly Random _rng;
    protected int _weeksInPhase;

    protected PhaseNodeBase(int seed = 0)
    {
        _rng = seed == 0 ? new Random() : new Random(seed + Phase.GetHashCode());
    }

    // ── Lifecycle ─────────────────────────────────────────────────────────

    public virtual void OnEnter(SeasonContext ctx)
    {
        ctx.CurrentPhase  = Phase;
        ctx.WeekInPhase   = 0;
        _weeksInPhase     = 0;
    }

    public virtual void OnExit(SeasonContext ctx) { }

    public abstract bool IsComplete(SeasonContext ctx);
    public abstract IPhaseNode? GetNextPhase(SeasonContext ctx);

    // ── Weekly tick ───────────────────────────────────────────────────────

    public virtual WeekSnapshot Tick(SeasonContext ctx, WeeklyDecision decision)
    {
        ctx.TotalWeeks++;
        ctx.WeekInPhase++;
        _weeksInPhase++;

        // Advance calendar month
        AdvanceMonth(ctx);

        var snapshot = new WeekSnapshot
        {
            WeekNumber   = ctx.TotalWeeks,
            Phase        = Phase,
            Month        = ctx.CurrentMonth,
            Year         = ctx.Year,
            ActionPoints = GetActionPoints(ctx),
        };

        // Apply passive weekly ticks
        ctx.ApplyWeeklyPassive(Phase);

        // Apply player decisions
        ApplyDecision(ctx, decision, snapshot);

        // Resolve game if this is a game week
        var game = GetScheduledGame(ctx);
        if (game != null)
        {
            snapshot.Game   = game;
            var outcome     = SimulateGame(ctx, game);
            snapshot.GameResult = outcome;
            ctx.ApplyGameResult(outcome, game.IsConference, game.IsRivalry);

            // Scheme XP from game execution
            ctx.AddSkillXP("Adaptability", 2);
            ctx.AddSkillXP("Composure",    1);
        }

        // Phase-specific passive XP
        ApplyPassiveXP(ctx);

        return snapshot;
    }

    // ── Overridable helpers ───────────────────────────────────────────────

    protected virtual int GetActionPoints(SeasonContext ctx) => 3;

    protected virtual GameWeekData? GetScheduledGame(SeasonContext ctx) => null;

    protected virtual void ApplyPassiveXP(SeasonContext ctx)
    {
        switch (Phase.GetCategory())
        {
            case SeasonCategory.RegularSeason:
                ctx.AddSkillXP("Adaptability", 1);
                ctx.AddSkillXP("Composure",    1);
                break;
            case SeasonCategory.Recruiting:
                ctx.AddSkillXP("Recruiting",   2);
                ctx.AddSkillXP("Charisma",     1);
                break;
            case SeasonCategory.Camp:
                ctx.AddSkillXP("Leadership",   2);
                ctx.AddSkillXP("Composure",    1);
                break;
            case SeasonCategory.SpringBall:
                ctx.AddSkillXP("Intelligence", 2);
                break;
            case SeasonCategory.StaffCarousel:
                ctx.AddSkillXP("Charisma",     1);
                ctx.AddSkillXP("Leadership",   1);
                break;
        }
    }

    // ── Action application ────────────────────────────────────────────────

    protected void ApplyDecision(SeasonContext ctx,
        WeeklyDecision decision, WeekSnapshot snap)
    {
        foreach (var action in decision.Actions)
        {
            switch (action.Type)
            {
                case WeeklyActionType.ExtraFilmSession:
                    ctx.UnitCohesion = Math.Clamp(ctx.UnitCohesion + 3, 0, 100);
                    ctx.AddSkillXP("Intelligence", 2);
                    snap.ActionEffects.Add("Extra film: unit cohesion +3");
                    break;

                case WeeklyActionType.PlayerMeeting:
                    ctx.PlayerTrust = Math.Clamp(ctx.PlayerTrust + 5, 0, 100);
                    ctx.AddSkillXP("Charisma", 2);
                    snap.ActionEffects.Add("Player meeting: trust +5");
                    break;

                case WeeklyActionType.RecruitingCall:
                    ctx.RecruitingMomentum = Math.Clamp(
                        ctx.RecruitingMomentum + 6, 0, 100);
                    ctx.AddSkillXP("Recruiting", 3);
                    snap.ActionEffects.Add("Recruiting call: momentum +6");
                    break;

                case WeeklyActionType.StaffMeeting:
                    ctx.BossRelationship = Math.Clamp(
                        ctx.BossRelationship + 4, 0, 100);
                    ctx.AddSkillXP("Leadership", 2);
                    snap.ActionEffects.Add("Staff meeting: boss relationship +4");
                    break;

                case WeeklyActionType.SchemeInstall:
                    ctx.UnitCohesion = Math.Clamp(ctx.UnitCohesion + 2, 0, 100);
                    ctx.AddSkillXP("Intelligence", 3);
                    if (decision.SchemeCardFocus != null)
                        ctx.AddSchemeXP(decision.SchemeCardFocus, 8);
                    snap.ActionEffects.Add("Scheme install: cohesion +2, scheme XP gained");
                    break;

                case WeeklyActionType.Rest:
                    ctx.TeamFatigue = Math.Clamp(ctx.TeamFatigue - 18, 0, 100);
                    ctx.AddSkillXP("Composure", 2);
                    snap.ActionEffects.Add("Rest: fatigue -18");
                    break;

                case WeeklyActionType.CommunityEvent:
                    ctx.PlayerTrust        = Math.Clamp(ctx.PlayerTrust + 3,        0, 100);
                    ctx.RecruitingMomentum = Math.Clamp(ctx.RecruitingMomentum + 4, 0, 100);
                    snap.ActionEffects.Add("Community event: trust +3, recruiting +4");
                    break;

                case WeeklyActionType.AnalyzeOpponent:
                    ctx.AddSkillXP("Intelligence", 4);
                    snap.ActionEffects.Add("Opponent analysis: intelligence XP +4");
                    break;

                case WeeklyActionType.NetworkingCall:
                    ctx.BossRelationship = Math.Clamp(ctx.BossRelationship + 2, 0, 100);
                    ctx.AddSkillXP("Charisma", 2);
                    snap.ActionEffects.Add("Networking call: connections strengthened");
                    break;

                case WeeklyActionType.SelfScout:
                    ctx.UnitCohesion = Math.Clamp(ctx.UnitCohesion + 4, 0, 100);
                    ctx.AddSkillXP("Intelligence", 3);
                    snap.ActionEffects.Add("Self-scout: unit cohesion +4");
                    break;
            }
        }
    }

    // ── Game simulation ───────────────────────────────────────────────────

    protected GameOutcome SimulateGame(SeasonContext ctx, GameWeekData game)
    {
        float teamStr = 50f
            + ctx.TeamMorale    * 0.12f
            + ctx.UnitCohesion  * 0.10f
            - ctx.TeamFatigue   * 0.07f
            + ctx.Coach.Skills.GetTechnicalSkill(ctx.Coach.Specialty) * 0.08f
            + (game.IsHome ? 6f : -3f);

        float oppStr  = game.OpponentRating;
        float winProb = 1f / (1f + MathF.Exp(-(teamStr - oppStr) / 18f));

        bool win      = _rng.NextSingle() < winProb;
        int  tScore   = win ? _rng.Next(21, 48) : _rng.Next(7,  31);
        int  oScore   = win ? _rng.Next(7,  28) : _rng.Next(21, 48);

        return new GameOutcome
        {
            TeamScore    = tScore,
            OppScore     = oScore,
            TotalYards   = _rng.Next(210, 490),
            Turnovers    = _rng.Next(0, 4),
            OppTurnovers = _rng.Next(0, 4),
        };
    }

    // ── Month advancement ─────────────────────────────────────────────────

    protected virtual void AdvanceMonth(SeasonContext ctx) { }

    // ── Shared transition helpers ─────────────────────────────────────────

    protected static ScheduledOpponent? DequeueOpponent(SeasonContext ctx)
        => ctx.UpcomingOpponents.Count > 0
           ? ctx.UpcomingOpponents.Dequeue()
           : null;
}

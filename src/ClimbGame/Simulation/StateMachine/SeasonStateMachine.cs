using ClimbGame.Simulation;
using ClimbGame.Simulation.Events;
using ClimbGame.Simulation.Phases;

namespace ClimbGame.Simulation.StateMachine;

/// <summary>
/// The season state machine.
/// Owns the current phase node and drives week-by-week progression.
/// Phases are generated dynamically — the machine never knows what
/// week 34 looks like until it reaches week 33.
/// </summary>
public class SeasonStateMachine
{
    private IPhaseNode      _currentPhase;
    private readonly EventPool _eventPool;
    private readonly Random    _rng;

    public SeasonContext    Context   { get; }
    public bool             IsOver    => Context.SeasonOver;
    public string           PhaseName => _currentPhase.Phase.DisplayName();
    public SeasonPhase      Phase     => _currentPhase.Phase;

    public SeasonStateMachine(SeasonContext ctx, IPhaseNode startingPhase,
        int seed = 0)
    {
        Context       = ctx;
        _currentPhase = startingPhase;
        _eventPool    = new EventPool(seed);
        _rng          = seed == 0 ? new Random() : new Random(seed);

        // Enter the first phase
        _currentPhase.OnEnter(ctx);
    }

    // ── Public API ────────────────────────────────────────────────────────

    /// <summary>
    /// Advance one week. Returns the snapshot of what happened.
    /// Returns null if the season is over.
    /// </summary>
    public WeekSnapshot? Step(WeeklyDecision? decision = null)
    {
        if (IsOver) return null;

        decision ??= WeeklyDecision.AutoResolve();

        // Snapshot state before the tick for delta computation
        var before = Context.Snapshot();

        // Run the current phase's weekly tick
        var snapshot = _currentPhase.Tick(Context, decision);

        // Pull context-aware events from the pool
        var events = _eventPool.Draw(Context, _currentPhase.Phase);
        snapshot.Events.AddRange(events);
        Context.EventLog.AddRange(events);

        // Compute stat deltas for UI
        snapshot.Delta = Context.ComputeDeltaSince(before);

        // Store in history
        Context.History.Add(snapshot);

        // Check if this phase is done
        if (_currentPhase.IsComplete(Context))
        {
            _currentPhase.OnExit(Context);
            var next = _currentPhase.GetNextPhase(Context);

            if (next == null)
            {
                Context.SeasonOver = true;
            }
            else
            {
                _currentPhase = next;
                _currentPhase.OnEnter(Context);
            }
        }

        return snapshot;
    }

    /// <summary>
    /// Peek at what the next week will look like without advancing.
    /// Used by the UI to show "coming up" info.
    /// </summary>
    public string PeekNextWeek()
    {
        if (IsOver) return "Season complete.";
        if (_currentPhase.IsComplete(Context))
        {
            var next = _currentPhase.GetNextPhase(Context);
            return next == null
                ? "Season complete."
                : $"Next: {next.Phase.DisplayName()}";
        }
        return _currentPhase.Phase.DisplayName();
    }

    /// <summary>
    /// Run the entire season headlessly (for AI coaches, testing).
    /// Returns the full snapshot history.
    /// </summary>
    public List<WeekSnapshot> RunToCompletion(int maxWeeks = 60)
    {
        var snapshots = new List<WeekSnapshot>();
        int safety    = 0;

        while (!IsOver && safety++ < maxWeeks)
        {
            var snap = Step(WeeklyDecision.AutoResolve());
            if (snap != null) snapshots.Add(snap);
        }

        return snapshots;
    }

    // ── Factory methods ───────────────────────────────────────────────────

    /// <summary>
    /// Create a college season machine starting at the staff carousel.
    /// </summary>
    public static SeasonStateMachine CreateCollege(
        SeasonContext ctx, int seed = 0)
    {
        var startingPhase = new StaffCarouselPhase(isCollege: true);
        return new SeasonStateMachine(ctx, startingPhase, seed);
    }

    /// <summary>
    /// Create an NFL season machine starting at the staff carousel.
    /// </summary>
    public static SeasonStateMachine CreateNFL(
        SeasonContext ctx, int seed = 0)
    {
        var startingPhase = new StaffCarouselPhase(isCollege: false);
        return new SeasonStateMachine(ctx, startingPhase, seed);
    }
}

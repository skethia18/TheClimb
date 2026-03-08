using ClimbGame.Simulation;
using ClimbGame.Simulation.StateMachine;

namespace ClimbGame.Simulation.Events;

/// <summary>
/// Generates contextually appropriate narrative events each week.
/// Events are weighted by the current situation — losing streaks,
/// pressure levels, recruiting momentum, and phase all affect
/// what fires and when.
/// </summary>
public class EventPool
{
    private readonly Random _rng;

    public EventPool(int seed = 0)
    {
        _rng = seed == 0 ? new Random() : new Random(seed + 999);
    }

    /// <summary>
    /// Draw 0-2 events appropriate for the current context.
    /// </summary>
    public List<LiveEvent> Draw(SeasonContext ctx, SeasonPhase phase)
    {
        var events = new List<LiveEvent>();

        // Pull from relevant pools weighted by context
        TryDrawPressureEvent(ctx, phase, events);
        TryDrawRelationshipEvent(ctx, phase, events);
        TryDrawRecruitingEvent(ctx, phase, events);
        TryDrawCarouselEvent(ctx, phase, events);
        TryDrawSchemeEvent(ctx, phase, events);

        return events;
    }

    // ── Pressure / media events ───────────────────────────────────────────

    private void TryDrawPressureEvent(SeasonContext ctx,
        SeasonPhase phase, List<LiveEvent> events)
    {
        if (phase.GetCategory() != SeasonCategory.RegularSeason) return;
        if (_rng.NextSingle() > 0.25f) return;

        if (ctx.IsOnLosingStreak(2) && ctx.PressureLevel >= 40)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.MediaStory,
                Headline = "Fan frustration growing",
                Detail   = ctx.PressureLevel >= 70
                    ? "Message boards are calling for the entire staff. HC is unusually quiet."
                    : "Online chatter is negative. Players are aware of it.",
            });
        }
        else if (ctx.IsOnWinStreak(4))
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.MediaStory,
                Headline = "National attention incoming",
                Detail   = "Your unit is getting mentioned in national coverage. Recruiting calls are up.",
            });
        }
        else if (ctx.JobSecurity < 30 && _rng.NextSingle() < 0.4f)
        {
            events.Add(new LiveEvent
            {
                Type             = LiveEventType.BossConversation,
                Headline         = "Coordinator requests a meeting",
                Detail           = "The expectations conversation is happening whether you want it or not.",
                RequiresDecision = false,
            });
        }
    }

    // ── Relationship events ───────────────────────────────────────────────

    private void TryDrawRelationshipEvent(SeasonContext ctx,
        SeasonPhase phase, List<LiveEvent> events)
    {
        if (_rng.NextSingle() > 0.18f) return;

        if (ctx.PlayerTrust >= 75 && _rng.NextSingle() < 0.3f)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.PlayerConversation,
                Headline = "A player comes to you voluntarily",
                Detail   = "High trust means players bring you problems before they become crises.",
            });
        }
        else if (ctx.PlayerTrust < 30 && phase.GetCategory() == SeasonCategory.RegularSeason)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.PlayerConversation,
                Headline = "Tension in the position room",
                Detail   = "Low trust is showing up in practice intensity and body language.",
            });
        }
        else if (ctx.BossRelationship >= 80)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.BossConversation,
                Headline = "Coordinator gives you more autonomy",
                Detail   = "Trust is high. You have more input on game-week decisions.",
            });
        }
    }

    // ── Recruiting events ─────────────────────────────────────────────────

    private void TryDrawRecruitingEvent(SeasonContext ctx,
        SeasonPhase phase, List<LiveEvent> events)
    {
        if (!phase.IsRecruitingLive()) return;
        if (_rng.NextSingle() > 0.20f) return;

        if (ctx.RecruitingMomentum >= 60 && ctx.IsOnWinStreak(3))
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.RecruitUpdate,
                Headline = "Top prospect requests an unofficial visit",
                Detail   = "Win streak + recruiting momentum is creating real interest.",
            });
        }
        else if (ctx.IsOnLosingStreak(3))
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.RecruitUpdate,
                Headline = "Recruit decommits amid losing streak",
                Detail   = "Losses are hurting the brand. A commitment flips to a competitor.",
            });
        }
        else if (ctx.RecruitingMomentum >= 40)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.RecruitUpdate,
                Headline = "Recruit interest trending up",
                Detail   = "A prospect has moved you to his top schools list.",
            });
        }
    }

    // ── Staff carousel events ─────────────────────────────────────────────

    private void TryDrawCarouselEvent(SeasonContext ctx,
        SeasonPhase phase, List<LiveEvent> events)
    {
        if (!phase.IsHiringWindow()) return;
        if (_rng.NextSingle() > 0.35f) return;

        string[] tiers =
        {
            "a G5 program",
            "a rebuilding Power Four",
            "an FCS dynasty",
            "a bowl-bound mid-major",
        };

        if (ctx.SeasonReputation >= 15)
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.JobPosting,
                Headline = $"Interest from {tiers[_rng.Next(tiers.Length)]}",
                Detail   = ctx.SeasonReputation >= 25
                    ? "Your work this season has been noticed nationally."
                    : "A program at your tier reached out informally.",
            });
        }
        else
        {
            events.Add(new LiveEvent
            {
                Type     = LiveEventType.StaffNews,
                Headline = "Staff carousel heating up",
                Detail   = "Several coaches in your tier are on the move. Jobs will open.",
            });
        }
    }

    // ── Scheme breakthrough events ────────────────────────────────────────

    private void TryDrawSchemeEvent(SeasonContext ctx,
        SeasonPhase phase, List<LiveEvent> events)
    {
        if (phase.GetCategory() is not SeasonCategory.RegularSeason
                                and not SeasonCategory.SpringBall) return;
        if (_rng.NextSingle() > 0.12f) return;
        if (ctx.UnitCohesion < 55) return;

        events.Add(new LiveEvent
        {
            Type     = LiveEventType.SchemeBreakthrough,
            Headline = "Scheme clicking — unit cohesion pays off",
            Detail   = "High cohesion is translating to execution. Players are anticipating, not just reacting.",
        });
    }
}

namespace ClimbGame.Simulation;

public enum SeasonPhase
{
    // ── Shared ────────────────────────────────────────────────────────────
    EarlySigningPeriod,
    NationalSigningDay,
    SpringPractice,
    DeadPeriod,
    SummerConditioning,
    FallCamp,

    // ── College ───────────────────────────────────────────────────────────
    CollegeWeek0,
    CollegeRegularSeason,
    RivalryWeek,
    ConferenceChampionship,
    BowlSelection,
    BowlPrep,
    BowlGame,
    CollegePlayoff,

    // ── NFL ───────────────────────────────────────────────────────────────
    NFLCombine,
    NFLFreeAgency,
    NFLDraft,
    OTAs,
    MandatoryMinicamp,
    NFLTrainingCamp,
    NFLPreseason,
    NFLRegularSeason,
    NFLByeWeek,
    NFLWildCard,
    NFLDivisional,
    NFLChampionship,
    SuperBowl,

    // ── Career ────────────────────────────────────────────────────────────
    StaffCarousel,
    ContractNegotiation,
}

public enum SeasonCategory
{
    Offseason,
    SpringBall,
    Recruiting,
    Camp,
    RegularSeason,
    Postseason,
    StaffCarousel,
}

public enum CalendarMonth
{
    January = 1, February, March, April, May, June,
    July, August, September, October, November, December
}

public static class SeasonPhaseExtensions
{
    public static SeasonCategory GetCategory(this SeasonPhase phase) => phase switch
    {
        SeasonPhase.EarlySigningPeriod     => SeasonCategory.Recruiting,
        SeasonPhase.NationalSigningDay     => SeasonCategory.Recruiting,
        SeasonPhase.DeadPeriod             => SeasonCategory.Recruiting,
        SeasonPhase.SpringPractice         => SeasonCategory.SpringBall,
        SeasonPhase.SummerConditioning     => SeasonCategory.Offseason,
        SeasonPhase.FallCamp               => SeasonCategory.Camp,
        SeasonPhase.NFLCombine             => SeasonCategory.Offseason,
        SeasonPhase.NFLFreeAgency          => SeasonCategory.Offseason,
        SeasonPhase.NFLDraft               => SeasonCategory.Offseason,
        SeasonPhase.OTAs                   => SeasonCategory.Offseason,
        SeasonPhase.MandatoryMinicamp      => SeasonCategory.Offseason,
        SeasonPhase.NFLTrainingCamp        => SeasonCategory.Camp,
        SeasonPhase.NFLPreseason           => SeasonCategory.RegularSeason,
        SeasonPhase.CollegeWeek0           => SeasonCategory.RegularSeason,
        SeasonPhase.CollegeRegularSeason   => SeasonCategory.RegularSeason,
        SeasonPhase.RivalryWeek            => SeasonCategory.RegularSeason,
        SeasonPhase.NFLRegularSeason       => SeasonCategory.RegularSeason,
        SeasonPhase.NFLByeWeek             => SeasonCategory.RegularSeason,
        SeasonPhase.ConferenceChampionship => SeasonCategory.Postseason,
        SeasonPhase.BowlSelection          => SeasonCategory.Postseason,
        SeasonPhase.BowlPrep               => SeasonCategory.Postseason,
        SeasonPhase.BowlGame               => SeasonCategory.Postseason,
        SeasonPhase.CollegePlayoff         => SeasonCategory.Postseason,
        SeasonPhase.NFLWildCard            => SeasonCategory.Postseason,
        SeasonPhase.NFLDivisional          => SeasonCategory.Postseason,
        SeasonPhase.NFLChampionship        => SeasonCategory.Postseason,
        SeasonPhase.SuperBowl              => SeasonCategory.Postseason,
        SeasonPhase.StaffCarousel          => SeasonCategory.StaffCarousel,
        SeasonPhase.ContractNegotiation    => SeasonCategory.StaffCarousel,
        _                                  => SeasonCategory.Offseason,
    };

    public static string DisplayName(this SeasonPhase phase) => phase switch
    {
        SeasonPhase.EarlySigningPeriod     => "Early Signing Period",
        SeasonPhase.NationalSigningDay     => "National Signing Day",
        SeasonPhase.SpringPractice         => "Spring Practice",
        SeasonPhase.DeadPeriod             => "Dead Period",
        SeasonPhase.SummerConditioning     => "Summer Conditioning",
        SeasonPhase.FallCamp               => "Fall Camp",
        SeasonPhase.CollegeWeek0           => "Week 0",
        SeasonPhase.CollegeRegularSeason   => "Regular Season",
        SeasonPhase.RivalryWeek            => "Rivalry Week",
        SeasonPhase.ConferenceChampionship => "Conference Championship",
        SeasonPhase.BowlSelection          => "Bowl Selection",
        SeasonPhase.BowlPrep               => "Bowl Prep",
        SeasonPhase.BowlGame               => "Bowl Game",
        SeasonPhase.CollegePlayoff         => "College Playoff",
        SeasonPhase.NFLCombine             => "NFL Combine",
        SeasonPhase.NFLFreeAgency          => "Free Agency",
        SeasonPhase.NFLDraft               => "NFL Draft",
        SeasonPhase.OTAs                   => "OTAs",
        SeasonPhase.MandatoryMinicamp      => "Mandatory Minicamp",
        SeasonPhase.NFLTrainingCamp        => "Training Camp",
        SeasonPhase.NFLPreseason           => "Preseason",
        SeasonPhase.NFLRegularSeason       => "Regular Season",
        SeasonPhase.NFLByeWeek             => "Bye Week",
        SeasonPhase.NFLWildCard            => "Wild Card",
        SeasonPhase.NFLDivisional          => "Divisional Round",
        SeasonPhase.NFLChampionship        => "Conference Championship",
        SeasonPhase.SuperBowl              => "Super Bowl",
        SeasonPhase.StaffCarousel          => "Staff Carousel",
        SeasonPhase.ContractNegotiation    => "Contract Negotiation",
        _                                  => phase.ToString(),
    };

    public static bool IsHiringWindow(this SeasonPhase phase) =>
        phase is SeasonPhase.StaffCarousel
              or SeasonPhase.ContractNegotiation
              or SeasonPhase.BowlSelection
              or SeasonPhase.NFLFreeAgency;

    public static bool IsRecruitingLive(this SeasonPhase phase) =>
        phase is not SeasonPhase.DeadPeriod
              and not SeasonPhase.SummerConditioning
              and not SeasonPhase.FallCamp;
}

using ClimbEngine.Core;
using ClimbGame.Screens;
using ClimbGame.Data;
using ClimbGame.Simulation;

// Load all game data first
var dataLoader = new DataLoader("data/");
dataLoader.LoadAll();

// ── WORLD BUILD TEST ─────────────────────────────────────────────────
var builder = new ClimbGame.World.WorldBuilder(
    dataDir: Path.Combine(AppContext.BaseDirectory, "data", "teams"),
    seed: 42
);
var world = builder.Build("slippery_rock", isCollegePath: true, startYear: 2025);

Console.WriteLine($"\n=== WORLD BUILD ===");
Console.WriteLine($"College teams: {world.CollegeTeams.Count}");
Console.WriteLine($"NFL teams:     {world.NFLTeams.Count}");

var bama = world.GetCollegeTeam("alabama");
Console.WriteLine($"Alabama HC:       {bama?.Staff.HeadCoach?.FullName} (rating {bama?.Staff.HeadCoach?.Rating})");
Console.WriteLine($"Alabama strength: {bama?.CurrentStrength}");
Console.WriteLine($"Alabama roster:   {bama?.Roster.StarterRating} avg starter");

Console.WriteLine("\nAP Poll top 5:");
foreach (var t in world.ApPoll().Take(5))
    Console.WriteLine($"  {t.FullName,-35} {t.Conference,-12} str={t.CurrentStrength}");

Console.WriteLine($"\nHot seat programs: {world.HotSeatPrograms().Count}");
var chiefs = world.GetNFLTeam("kansas_city_chiefs");
Console.WriteLine($"Chiefs HC: {chiefs?.Staff.HeadCoach?.FullName} (rating {chiefs?.Staff.HeadCoach?.Rating})");
// ── END WORLD BUILD TEST ─────────────────────────────────────────────

// ── STATE MACHINE TEST ───────────────────────────────────────────────
var ctx = new ClimbGame.Simulation.StateMachine.SeasonContext
{
    Year          = 2025,
    IsCollegePath = true,
    ProgramName   = "Slippery Rock",
    PlayerRole    = CoachingRole.GraduateAssistant,
    Coach         = GameState.Current.Coach,
    World         = world,   // ← add this line
};

var machine = ClimbGame.Simulation.StateMachine.SeasonStateMachine
    .CreateCollege(ctx, seed: 42);

Console.WriteLine($"\n=== RUNNING FULL SEASON: {ctx.ProgramName} {ctx.Year} ===\n");

var history = machine.RunToCompletion();

foreach (var snap in history)
{
    string game = snap.GameResult != null
        ? $"  [{snap.GameResult.ResultLabel} {snap.GameResult.Display}]" : "";
    string events = snap.Events.Count > 0
        ? $"\n      >> {snap.Events[0].Headline}" : "";
    Console.WriteLine(
        $"  Wk {snap.WeekNumber,2} | {snap.Month,-10} | " +
        $"{snap.Phase.DisplayName(),-28} | AP:{snap.ActionPoints}{game}{events}");
}

Console.WriteLine($"\nFinal record: {ctx.RecordDisplay}");
Console.WriteLine($"Season reputation: {ctx.SeasonReputation}");
Console.WriteLine($"Total weeks simulated: {history.Count}");
// ── END STATE MACHINE TEST ───────────────────────────────────────────

var config = new EngineConfig
{
    WindowTitle  = "The Climb",
    WindowWidth  = 1280,
    WindowHeight = 720,
    TargetFPS    = 60,
    DataPath     = "data/",
    ModsPath     = "mods/"
};

var engine = new Engine(config);
engine.RegisterScreen("MainMenu",       () => new MainMenuScreen(dataLoader));
engine.RegisterScreen("CareerCreation", () => new CareerCreationScreen());
engine.Run();
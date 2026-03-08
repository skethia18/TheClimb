using Raylib_cs;
using ClimbEngine.Screens;
using ClimbEngine.Assets;

namespace ClimbEngine.Core;

public class Engine
{
    private readonly EngineConfig _config;
    private readonly ScreenManager _screenManager;
    private readonly AssetCache _assetCache;
    private readonly Dictionary<string, Func<Screen>> _screenFactories = new();

    public Engine(EngineConfig config)
    {
        _config = config;
        _screenManager = new ScreenManager();
        _assetCache = new AssetCache();
    }

    public void RegisterScreen(string name, Func<Screen> factory)
    {
        _screenFactories[name] = factory;
    }

    public void Run()
    {
        Raylib.InitWindow(_config.WindowWidth, _config.WindowHeight, _config.WindowTitle);
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(_config.TargetFPS);

        // Boot into the first registered screen
        var firstScreen = _screenFactories.First().Value();
        firstScreen.SetEngine(this);
        _screenManager.Push(firstScreen);

        while (!Raylib.WindowShouldClose())
        {
            float delta = Raylib.GetFrameTime();

            // Update
            _screenManager.Current?.Update(delta);

            // Render
            Raylib.BeginDrawing();
            Raylib.ClearBackground(new Color(232, 225, 210, 255));
            _screenManager.Current?.Render();
            Raylib.EndDrawing();
        }

        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }

    // Called by screens to navigate
    public void PushScreen(string name)
    {
        if (!_screenFactories.TryGetValue(name, out var factory))
            throw new Exception($"Screen '{name}' not registered.");
        var screen = factory();
        screen.SetEngine(this);
        _screenManager.Push(screen);
    }

    public void PopScreen() => _screenManager.Pop();

    public AssetCache Assets => _assetCache;
}
namespace ClimbEngine.Core;

public class EngineConfig
{
    public string WindowTitle { get; set; } = "Game";
    public int WindowWidth { get; set; } = 1280;
    public int WindowHeight { get; set; } = 720;
    public int TargetFPS { get; set; } = 60;
    public string DataPath { get; set; } = "data/";
    public string ModsPath { get; set; } = "mods/";
}

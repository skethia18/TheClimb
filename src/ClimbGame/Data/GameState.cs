namespace ClimbGame.Data;

public class GameState
{
    public PlayerCoach Coach { get; set; } = new();
    public bool IsNewGame    { get; set; } = true;

    // Singleton-style access passed through screens
    private static GameState? _instance;
    public static GameState Current => _instance ??= new GameState();
    public static void Reset() => _instance = new GameState();
}
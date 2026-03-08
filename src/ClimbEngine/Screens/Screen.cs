using ClimbEngine.Core;

namespace ClimbEngine.Screens;

public abstract class Screen
{
    protected Engine Engine { get; private set; } = null!;

    public void SetEngine(Engine engine) => Engine = engine;

    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public virtual void OnResume() { }

    public abstract void Update(float delta);
    public abstract void Render();
}
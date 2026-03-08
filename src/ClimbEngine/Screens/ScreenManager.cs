namespace ClimbEngine.Screens;

public class ScreenManager
{
    private readonly Stack<Screen> _stack = new();

    public Screen? Current => _stack.Count > 0 ? _stack.Peek() : null;

    public void Push(Screen screen)
    {
        _stack.TryPeek(out var previous);
        previous?.OnExit();
        _stack.Push(screen);
        screen.OnEnter();
    }

    public void Pop()
    {
        if (_stack.Count == 0) return;
        _stack.Pop().OnExit();
        _stack.TryPeek(out var resumed);
        resumed?.OnResume();
    }
}
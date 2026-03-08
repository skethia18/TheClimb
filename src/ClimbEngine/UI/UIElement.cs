namespace ClimbEngine.UI;

public abstract class UIElement
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public bool Visible { get; set; } = true;

    public UIElement(float x, float y, float width, float height)
    {
        X = x; Y = y; Width = width; Height = height;
    }

    public abstract void Update(float delta);
    public abstract void Render();

    // Helper — is the mouse currently over this element?
    protected bool IsHovered()
    {
        var mouse = Raylib_cs.Raylib.GetMousePosition();
        return mouse.X >= X && mouse.X <= X + Width
            && mouse.Y >= Y && mouse.Y <= Y + Height;
    }
}
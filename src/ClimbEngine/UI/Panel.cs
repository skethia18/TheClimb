using Raylib_cs;

namespace ClimbEngine.UI;

public class Panel : UIElement
{
    public Color BackgroundColor { get; set; }
    public Color BorderColor { get; set; }
    public int BorderThickness { get; set; }
    public List<UIElement> Children { get; } = new();

    public Panel(float x, float y, float width, float height,
                 Color? backgroundColor = null,
                 Color? borderColor = null,
                 int borderThickness = 1)
        : base(x, y, width, height)
    {
        BackgroundColor = backgroundColor ?? UIColors.Panel;
        BorderColor     = borderColor     ?? UIColors.Border;
        BorderThickness = borderThickness;
    }

    public Panel Add(UIElement child)
    {
        Children.Add(child);
        return this; // fluent — lets you chain .Add().Add()
    }

    public override void Update(float delta)
    {
        if (!Visible) return;
        foreach (var child in Children)
            child.Update(delta);
    }

    public override void Render()
    {
        if (!Visible) return;

        // Background
        Raylib.DrawRectangle((int)X, (int)Y, (int)Width, (int)Height, BackgroundColor);

        // Border
        if (BorderThickness > 0)
            Raylib.DrawRectangleLinesEx(
                new Rectangle(X, Y, Width, Height),
                BorderThickness,
                BorderColor
            );

        // Children
        foreach (var child in Children)
            child.Render();
    }
}
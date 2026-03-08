using Raylib_cs;

namespace ClimbEngine.UI;

public class Divider : UIElement
{
    public Color LineColor { get; set; }

    public Divider(float x, float y, float width, Color? color = null)
        : base(x, y, width, 1)
    {
        LineColor = color ?? UIColors.Border;
    }

    public override void Update(float delta) { }

    public override void Render()
    {
        if (!Visible) return;
        Raylib.DrawLineEx(
            new System.Numerics.Vector2(X, Y),
            new System.Numerics.Vector2(X + Width, Y),
            1f,
            LineColor
        );
    }
}
using Raylib_cs;

namespace ClimbEngine.UI;

public class Badge : UIElement
{
    public string Text { get; set; }
    public Color BackgroundColor { get; set; }
    public Color TextColor { get; set; }
    private const int Padding = 8;
    private const int FontSize = 12;

    public Badge(float x, float y, string text,
                 Color? backgroundColor = null,
                 Color? textColor = null)
        : base(x, y, 0, 20)
    {
        Text            = text;
        BackgroundColor = backgroundColor ?? new Color(42, 74, 40, 255);
        TextColor       = textColor       ?? UIColors.Lime;

        // Auto-size width based on text
        Width = Raylib.MeasureText(text, FontSize) + Padding * 2;
    }

    public override void Update(float delta) { }

    public override void Render()
    {
        if (!Visible) return;
        Raylib.DrawRectangle((int)X, (int)Y, (int)Width, (int)Height, BackgroundColor);
        Raylib.DrawText(Text, (int)(X + Padding), (int)(Y + 4), FontSize, TextColor);
    }
}
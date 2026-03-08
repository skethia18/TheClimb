using Raylib_cs;

namespace ClimbEngine.UI;

public enum TextAlign { Left, Center, Right }

public class Label : UIElement
{
    public string Text { get; set; }
    public int FontSize { get; set; }
    public Color TextColor { get; set; }
    public TextAlign Align { get; set; }

    public Label(float x, float y, string text,
                 int fontSize = 18,
                 Color? color = null,
                 TextAlign align = TextAlign.Left)
        : base(x, y, 0, fontSize)
    {
        Text      = text;
        FontSize  = fontSize;
        TextColor = color ?? UIColors.Chalk;
        Align     = align;
    }

    public override void Update(float delta) { }

    public override void Render()
    {
        if (!Visible) return;

        int textWidth = Raylib.MeasureText(Text, FontSize);
        float drawX = Align switch
        {
            TextAlign.Center => X - textWidth / 2f,
            TextAlign.Right  => X - textWidth,
            _                => X
        };

        Raylib.DrawText(Text, (int)drawX, (int)Y, FontSize, TextColor);
    }
}
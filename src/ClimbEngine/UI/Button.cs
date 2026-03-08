using Raylib_cs;

namespace ClimbEngine.UI;

public class Button : UIElement
{
    public string Text { get; set; }
    public int FontSize { get; set; }
    public Color NormalColor { get; set; }
    public Color HoverColor { get; set; }
    public Color TextColor { get; set; }
    public Color BorderColor { get; set; }
    public Action? OnClick { get; set; }

    private bool _hovered;

    public Button(float x, float y, float width, float height,
                  string text,
                  Action? onClick = null,
                  int fontSize = 18)
        : base(x, y, width, height)
    {
        Text        = text;
        OnClick     = onClick;
        FontSize    = fontSize;
        NormalColor = UIColors.Panel;
        HoverColor  = new Color(55, 44, 33, 255);
        TextColor   = UIColors.Chalk;
        BorderColor = UIColors.Border;
    }

    public override void Update(float delta)
    {
        if (!Visible) return;
        _hovered = IsHovered();
        if (_hovered && Raylib.IsMouseButtonPressed(MouseButton.Left))
            OnClick?.Invoke();
    }

    public override void Render()
    {
        if (!Visible) return;

        var bg = _hovered ? HoverColor : NormalColor;
        var border = _hovered ? UIColors.Lime : BorderColor;

        Raylib.DrawRectangle((int)X, (int)Y, (int)Width, (int)Height, bg);
        Raylib.DrawRectangleLinesEx(new Rectangle(X, Y, Width, Height), 1, border);

        // Center the text inside the button
        int textWidth = Raylib.MeasureText(Text, FontSize);
        int textX = (int)(X + (Width - textWidth) / 2f);
        int textY = (int)(Y + (Height - FontSize) / 2f);
        Raylib.DrawText(Text, textX, textY, FontSize, TextColor);
    }
}
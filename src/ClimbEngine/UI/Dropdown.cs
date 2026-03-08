using Raylib_cs;

namespace ClimbEngine.UI;

public class DropdownOption
{
    public string Label    { get; set; } = "";
    public string SubLabel { get; set; } = "";
    public string Value    { get; set; } = "";
    // Team colors
    public Color Primary   { get; set; } = new Color((byte)50,  (byte)50,  (byte)50,  (byte)255);
    public Color Secondary { get; set; } = new Color((byte)220, (byte)220, (byte)220, (byte)255);
}

public class Dropdown : UIElement
{
    private readonly List<DropdownOption> _options;
    private bool   _open      = false;
    private int    _selected  = -1;
    private float  _scrollY   = 0f;
    private const int HeaderH  = 48;
    private const int ItemH    = 56;
    private const int MaxVisible = 7; // visible rows before scroll
    private readonly string _placeholder;
    private readonly Action<int>? _onSelect;

    public int    SelectedIndex  => _selected;
    public bool   IsOpen         => _open;
    public DropdownOption? Selected =>
        _selected >= 0 ? _options[_selected] : null;

    public Dropdown(float x, float y, float width,
                    List<DropdownOption> options,
                    string placeholder = "Select...",
                    Action<int>? onSelect = null)
        : base(x, y, width, HeaderH)
    {
        _options     = options;
        _placeholder = placeholder;
        _onSelect    = onSelect;
    }

    // Returns true if the dropdown is open and consumed the click
    // — callers should skip their own click handling when this is true
    public bool IsBlockingInput()
    {
        if (!_open) return false;
        // If open, the entire area from header down to bottom of list is "ours"
        float listH = Math.Min(_options.Count, MaxVisible) * ItemH;
        var   m     = Raylib.GetMousePosition();
        return HitF(m, X, Y, Width, HeaderH + listH);
    }

    public override void Update(float delta)
    {
        if (!Visible) return;
        var mouse = Raylib.GetMousePosition();

        // Mouse wheel scrolling when open
        if (_open)
        {
            float listH = Math.Min(_options.Count, MaxVisible) * ItemH;
            if (HitF(mouse, X, Y + HeaderH, Width, listH))
            {
                float wheel = Raylib.GetMouseWheelMove();
                if (wheel != 0)
                {
                    float maxScroll = Math.Max(0, _options.Count - MaxVisible) * ItemH;
                    _scrollY = Math.Clamp(_scrollY - wheel * ItemH, 0, maxScroll);
                }
            }
        }

        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;

        // Click on header — toggle
        if (HitF(mouse, X, Y, Width, HeaderH))
        {
            _open = !_open;
            return;
        }

        if (_open)
        {
            float listH    = Math.Min(_options.Count, MaxVisible) * ItemH;
            float listTop  = Y + HeaderH;
            float listBot  = listTop + listH;

            if (HitF(mouse, X, listTop, Width, listH))
            {
                // Which item was clicked?
                float relY   = mouse.Y - listTop + _scrollY;
                int   idx    = (int)(relY / ItemH);
                if (idx >= 0 && idx < _options.Count)
                {
                    _selected = idx;
                    _open     = false;
                    _onSelect?.Invoke(idx);
                }
                return;
            }

            // Click outside list — close
            _open = false;
        }
    }

    public override void Render()
    {
        if (!Visible) return;

        // ── Header ───────────────────────────────────────────────────────
        Color headerBg, headerBorder;
        if (_selected >= 0)
        {
            headerBg     = _options[_selected].Primary;
            headerBorder = _open ? UIColors.Lime : _options[_selected].Secondary;
        }
        else
        {
            headerBg     = new Color((byte)30, (byte)55, (byte)22, (byte)220);
            headerBorder = _open ? UIColors.Lime :
                           new Color((byte)100, (byte)150, (byte)75, (byte)255);
        }

        Raylib.DrawRectangle((int)X, (int)Y, (int)Width, HeaderH, headerBg);
        Raylib.DrawRectangleLinesEx(
            new Rectangle(X, Y, Width, HeaderH), 1, headerBorder);

        string headerText = _selected >= 0
            ? _options[_selected].Label : _placeholder;
        Color headerTextColor = _selected >= 0
            ? _options[_selected].Secondary
            : new Color((byte)180, (byte)210, (byte)155, (byte)255);

        Raylib.DrawText(headerText,
            (int)X + 14, (int)Y + 14, 17, headerTextColor);

        // Arrow
        string arrow = _open ? "^" : "v";
        Raylib.DrawText(arrow,
            (int)(X + Width - 30), (int)Y + 14, 16,
            new Color((byte)180, (byte)220, (byte)150, (byte)255));

        if (!_open) return;

        // ── Dropdown list ─────────────────────────────────────────────────
        int    visible  = Math.Min(_options.Count, MaxVisible);
        float  listH    = visible * ItemH;
        float  listTop  = Y + HeaderH;

        // Shadow behind list
        Raylib.DrawRectangle(
            (int)X + 3, (int)listTop + 3,
            (int)Width, (int)listH,
            new Color((byte)0, (byte)0, (byte)0, (byte)80));

        // Scissor clip so items don't draw outside the list area
        Raylib.BeginScissorMode(
            (int)X, (int)listTop, (int)Width, (int)listH);

        for (int i = 0; i < _options.Count; i++)
        {
            var   opt  = _options[i];
            float itemY = listTop + i * ItemH - _scrollY;

            // Skip items scrolled out of view
            if (itemY + ItemH < listTop || itemY > listTop + listH) continue;

            bool isSel = _selected == i;
            bool isHov = HitF(Raylib.GetMousePosition(),
                X, itemY, Width, ItemH);

            // Background — team primary color, brightened on hover/selected
            Color bg = isSel
                ? Brighten(opt.Primary, 40)
                : isHov
                ? Brighten(opt.Primary, 20)
                : opt.Primary;

            Raylib.DrawRectangle((int)X, (int)itemY, (int)Width, ItemH, bg);

            // Left accent stripe — secondary color
            Raylib.DrawRectangle((int)X, (int)itemY, 5, ItemH, opt.Secondary);

            // Separator line
            Raylib.DrawLine(
                (int)X, (int)(itemY + ItemH - 1),
                (int)(X + Width), (int)(itemY + ItemH - 1),
                new Color((byte)0, (byte)0, (byte)0, (byte)60));

            // School name — secondary color
            Raylib.DrawText(opt.Label,
                (int)X + 16, (int)itemY + 9, 17, opt.Secondary);

            // SubLabel — secondary color, dimmed
            Color subColor = new Color(
                (byte)Math.Clamp(opt.Secondary.R - 40, 0, 255),
                (byte)Math.Clamp(opt.Secondary.G - 40, 0, 255),
                (byte)Math.Clamp(opt.Secondary.B - 40, 0, 255),
                (byte)200);
            Raylib.DrawText(opt.SubLabel,
                (int)X + 16, (int)itemY + 33, 11, subColor);

            // Checkmark if selected
            if (isSel)
                Raylib.DrawText("[*]",
                    (int)(X + Width - 45), (int)itemY + 17,
                    13, opt.Secondary);
        }

        Raylib.EndScissorMode();

        // List border
        Raylib.DrawRectangleLinesEx(
            new Rectangle(X, listTop, Width, listH),
            1, new Color((byte)80, (byte)120, (byte)60, (byte)255));

        // Scrollbar (if needed)
        if (_options.Count > MaxVisible)
        {
            float totalH    = _options.Count * ItemH;
            float thumbH    = listH * (listH / totalH);
            float thumbY    = listTop + (_scrollY / totalH) * listH;
            float scrollX   = X + Width - 8;

            Raylib.DrawRectangle(
                (int)scrollX, (int)listTop, 6, (int)listH,
                new Color((byte)30, (byte)50, (byte)20, (byte)180));
            Raylib.DrawRectangle(
                (int)scrollX, (int)thumbY, 6, (int)thumbH,
                new Color((byte)140, (byte)210, (byte)100, (byte)200));
        }
    }

    private static Color Brighten(Color c, int amount) =>
        new Color(
            (byte)Math.Clamp(c.R + amount, 0, 255),
            (byte)Math.Clamp(c.G + amount, 0, 255),
            (byte)Math.Clamp(c.B + amount, 0, 255),
            c.A);

    private static bool HitF(System.Numerics.Vector2 m,
        float x, float y, float w, float h)
        => m.X >= x && m.X <= x + w && m.Y >= y && m.Y <= y + h;
}
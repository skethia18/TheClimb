using Raylib_cs;

namespace ClimbEngine.UI;

public static class UIColors
{
    // Backgrounds — warm parchment/cream tones
    public static readonly Color Dark        = new(232, 225, 210, 255); // warm cream — main bg
    public static readonly Color Panel       = new(218, 208, 190, 255); // slightly darker panel
    public static readonly Color PanelAlt    = new(205, 194, 174, 255); // card surface

    // Borders
    public static readonly Color Border      = new(160, 145, 120, 255); // warm tan border
    public static readonly Color BorderLight = new(190, 175, 148, 255); // hover border

    // Text
    public static readonly Color Chalk       = new(40,  32,  22,  255); // deep warm brown — primary text
    public static readonly Color ChalkDim    = new(90,  78,  62,  255); // secondary text
    public static readonly Color Steel       = new(100, 90,  75,  255); // muted text

    // Accents
    public static readonly Color Lime        = new(72,  130, 55,  255); // forest green — primary accent
    public static readonly Color LimeDim     = new(100, 155, 80,  255); // softer green
    public static readonly Color Gold        = new(180, 138, 50,  255); // warm gold
    public static readonly Color Red         = new(175, 65,  50,  255); // muted red

    // Utility
    public static readonly Color Transparent = new(0,   0,   0,   0);
}
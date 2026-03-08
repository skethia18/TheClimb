using Raylib_cs;
using System.Numerics;
using ClimbEngine.Screens;
using ClimbEngine.UI;
using ClimbGame.Data;

namespace ClimbGame.Screens;

public class MainMenuScreen : Screen
{
    private Panel _root = null!;
    private readonly DataLoader _data;

    public MainMenuScreen(DataLoader data)
    {
        _data = data;
    }

    public override void OnEnter() => Build();

    private void Build()
    {
        // Root is transparent — field is drawn directly in Render()
        _root = new Panel(0, 0, 1280, 720,
            new Color((byte)0, (byte)0, (byte)0, (byte)0), null, 0);

        // ── Left content panel ───────────────────────────────────────────
        _root.Add(new Panel(50, 60, 560, 600,
            new Color((byte)240, (byte)232, (byte)210, (byte)220), UIColors.Border));

        _root.Add(new Label(80, 88,  "THE",   20, UIColors.Steel));
        _root.Add(new Label(80, 106, "CLIMB", 88, UIColors.Lime));
        _root.Add(new Label(80, 206,
            "A Football Coaching Career Simulation",
            16, UIColors.Steel));
        _root.Add(new Divider(80, 236, 500, UIColors.Border));

        _root.Add(new Label(80, 254,
            "Start as nobody.\nBecome something.",
            15, new Color((byte)80, (byte)65, (byte)45, (byte)255)));
        _root.Add(new Divider(80, 300, 500, UIColors.Border));

        // Menu buttons
        _root.Add(MakeBtn(80, 318, "NEW CAREER",
            () => Engine.PushScreen("CareerCreation")));
        _root.Add(MakeBtn(80, 376, "LOAD CAREER",
            () => Console.WriteLine("Load")));
        _root.Add(MakeBtn(80, 434, "SETTINGS",
            () => Console.WriteLine("Settings")));
        _root.Add(MakeBtn(80, 492, "QUIT",
            () => Raylib.CloseWindow()));

        // ── Right stat panel ─────────────────────────────────────────────
        _root.Add(new Panel(670, 60, 560, 600,
            new Color((byte)240, (byte)232, (byte)210, (byte)210), UIColors.Border));

        _root.Add(new Label(692, 78,  "LAST CAREER", 11, UIColors.LimeDim));
        _root.Add(new Divider(692, 96, 516, UIColors.Border));
        _root.Add(new Label(692, 112, "No career loaded.", 15, UIColors.Steel));

        _root.Add(new Divider(692, 560, 516, UIColors.Border));
        _root.Add(new Label(692, 574, "DATA LOADED", 11, UIColors.LimeDim));
        _root.Add(new Label(692, 592,
            $"{_data.SchemeCards.Count} scheme cards", 14, UIColors.Steel));

        // Footer badge
        _root.Add(new Badge(80, 690, "v0.1 PRE-ALPHA",
            new Color((byte)195, (byte)185, (byte)162, (byte)200), UIColors.Steel));
    }


    private Button MakeBtn(float x, float y, string text, Action onClick)
    {
        var b = new Button(x, y, 500, 46, text, onClick, 18);
        b.NormalColor = new Color((byte)235, (byte)228, (byte)210, (byte)200);
        b.HoverColor  = new Color((byte)200, (byte)225, (byte)175, (byte)230);
        b.BorderColor = UIColors.Border;
        b.TextColor   = new Color((byte)40,  (byte)30,  (byte)18,  (byte)255);
        return b;
    }

    public override void Update(float delta) => _root.Update(delta);

    public override void Render()
    {
        DrawField();
        _root.Render();
    }

    private void DrawField()
    {
        // ── Base grass ───────────────────────────────────────────────────
        var grassLight = new Color((byte)68,  (byte)130, (byte)62,  (byte)255);
        var grassDark  = new Color((byte)55,  (byte)108, (byte)50,  (byte)255);

        int stripeW = 1280 / 10;
        for (int i = 0; i < 10; i++)
        {
            var col = i % 2 == 0 ? grassLight : grassDark;
            Raylib.DrawRectangle(i * stripeW, 0, stripeW, 720, col);
        }

        // ── Yard lines ───────────────────────────────────────────────────
        var lineColor = new Color((byte)255, (byte)255, (byte)255, (byte)160);
        var hashColor = new Color((byte)255, (byte)255, (byte)255, (byte)120);
        var boldLine  = new Color((byte)255, (byte)255, (byte)255, (byte)200);

        for (int i = 0; i <= 11; i++)
        {
            int y = i * 65;
            float thickness = (i == 5 || i == 6) ? 2f : 1f;
            Raylib.DrawLineEx(
                new Vector2(0, y), new Vector2(1280, y),
                thickness,
                i is 0 or 11 ? boldLine : lineColor);
        }

        // ── Hash marks ───────────────────────────────────────────────────
        int leftHash  = 420;
        int rightHash = 860;
        int hashLen   = 20;

        for (int i = 0; i <= 11; i++)
        {
            int y = i * 65 + 32;
            Raylib.DrawLineEx(
                new Vector2(leftHash, y),
                new Vector2(leftHash + hashLen, y),
                1.5f, hashColor);
            Raylib.DrawLineEx(
                new Vector2(rightHash, y),
                new Vector2(rightHash + hashLen, y),
                1.5f, hashColor);
        }

        // ── Yard numbers ─────────────────────────────────────────────────
        string[] yardNums = { "G", "10", "20", "30", "40", "50", "40", "30", "20", "10", "G" };
        var numColor = new Color((byte)255, (byte)255, (byte)255, (byte)130);
        for (int i = 0; i <= 10; i++)
        {
            int y = i * 65 + 18;
            Raylib.DrawText(yardNums[i], 12, y, 18, numColor);
            int nw = Raylib.MeasureText(yardNums[i], 18);
            Raylib.DrawText(yardNums[i], 1268 - nw, y, 18, numColor);
        }

        // ── End zones ────────────────────────────────────────────────────
        var ezColor = new Color((byte)45, (byte)95, (byte)42, (byte)255);
        Raylib.DrawRectangle(0, 0,   1280, 30, ezColor);
        Raylib.DrawRectangle(0, 690, 1280, 30, ezColor);

        var ezTextColor = new Color((byte)255, (byte)255, (byte)255, (byte)100);
        int ezW = Raylib.MeasureText("THE CLIMB", 16);
        Raylib.DrawText("THE CLIMB", (1280 - ezW) / 2, 8,   16, ezTextColor);
        Raylib.DrawText("THE CLIMB", (1280 - ezW) / 2, 698, 16, ezTextColor);

        // ── Vignette ─────────────────────────────────────────────────────
        for (int i = 0; i < 80; i++)
        {
            int alpha = 120 - (int)(i * 1.5f);
            if (alpha <= 0) break;
            var vCol = new Color((byte)0, (byte)0, (byte)0, (byte)alpha);
            Raylib.DrawRectangleLinesEx(
                new Rectangle(i, i, 1280 - i * 2, 720 - i * 2),
                1, vCol);
        }
    }
}
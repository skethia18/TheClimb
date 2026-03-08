using Raylib_cs;
using ClimbEngine.Screens;
using ClimbEngine.UI;
using ClimbGame.Data;

namespace ClimbGame.Screens;

public class CareerCreationScreen : Screen
{
    private enum CreationStep { Name, GradProgram, Specialty, Personality, Confirm }
    private CreationStep _step = CreationStep.Name;

    private readonly PlayerCoach _draft = new();

    // Name fields
    private string _firstName = "";
    private string _lastName  = "";
    private string _ageInput  = "28";
    private enum NameField { First, Last, Age, None }
    private NameField _activeField = NameField.None;

    // Stored personality answers so we can go back
    private readonly Dictionary<int, int> _questionAnswers = new();
    private int _currentQuestion = 0;
    private readonly PersonalityQuestion[] _questions = BuildQuestions();

    // School dropdown
    private Dropdown _schoolDropdown = null!;
    private int      _selectedSchool = -1;

    private Panel _root = null!;

    // ── Schools ───────────────────────────────────────────────────────────
    

    private static readonly List<DropdownOption> Schools = new()
    {
        // ── Power Four Established ────────────────────────────────────────
        new() { Value="alabama",    Label="Alabama",
            SubLabel="Power Four  |  Established  |  National network, fierce GA competition",
            Primary=new Color((byte)158,(byte)27, (byte)52, (byte)255),   // Crimson
            Secondary=new Color((byte)255,(byte)210,(byte)130,(byte)255) },// Gold

        new() { Value="ohio_state", Label="Ohio State",
            SubLabel="Power Four  |  Established  |  Elite pipeline, high expectations",
            Primary=new Color((byte)187,(byte)0,  (byte)0,  (byte)255),   // Scarlet
            Secondary=new Color((byte)200,(byte)155,(byte)60,(byte)255) }, // Gray/Gold

        new() { Value="georgia",    Label="Georgia",
            SubLabel="Power Four  |  Established  |  Recent dynasty, deep recruiting ties",
            Primary=new Color((byte)186,(byte)12, (byte)47, (byte)255),   // Red
            Secondary=new Color((byte)0,  (byte)0,  (byte)0,  (byte)200) }, // Black

        new() { Value="clemson",    Label="Clemson",
            SubLabel="Power Four  |  Established  |  Strong ACC network, demanding culture",
            Primary=new Color((byte)245,(byte)90, (byte)0,  (byte)255),   // Orange
            Secondary=new Color((byte)82, (byte)45, (byte)128,(byte)255) }, // Purple

        new() { Value="michigan",   Label="Michigan",
            SubLabel="Power Four  |  Established  |  Historic program, loyal alumni network",
            Primary=new Color((byte)0,  (byte)39, (byte)76, (byte)255),   // Maize blue
            Secondary=new Color((byte)255,(byte)203,(byte)5, (byte)255) }, // Maize

        new() { Value="texas",      Label="Texas",
            SubLabel="Power Four  |  Established  |  Big resources, outsized scrutiny",
            Primary=new Color((byte)191,(byte)87, (byte)0,  (byte)255),   // Burnt Orange
            Secondary=new Color((byte)255,(byte)255,(byte)255,(byte)255) },// White

        // ── Power Four Rebuilding ─────────────────────────────────────────
        new() { Value="nebraska",   Label="Nebraska",
            SubLabel="Power Four  |  Rebuilding  |  Passionate fanbase, pressure to restore glory",
            Primary=new Color((byte)208,(byte)0,  (byte)0,  (byte)255),   // Husker red
            Secondary=new Color((byte)255,(byte)255,(byte)255,(byte)255) },

        new() { Value="tennessee",  Label="Tennessee",
            SubLabel="Power Four  |  Rebuilding  |  SEC money, searching for identity",
            Primary=new Color((byte)255,(byte)130,(byte)0,  (byte)255),   // UT Orange
            Secondary=new Color((byte)255,(byte)255,(byte)255,(byte)255) },

        new() { Value="miami_fl",   Label="Miami (FL)",
            SubLabel="Power Four  |  Rebuilding  |  Recruiting hotbed, inconsistent admin",
            Primary=new Color((byte)0,  (byte)100,(byte)75, (byte)255),   // Green
            Secondary=new Color((byte)240,(byte)106,(byte)0, (byte)255) }, // Orange

        new() { Value="usc",        Label="USC",
            SubLabel="Power Four  |  Rebuilding  |  LA market, volatile HC tenure history",
            Primary=new Color((byte)153,(byte)0,  (byte)0,  (byte)255),   // Cardinal
            Secondary=new Color((byte)255,(byte)200,(byte)0, (byte)255) }, // Gold

        new() { Value="florida",    Label="Florida",
            SubLabel="Power Four  |  Rebuilding  |  SEC depth, strong Florida recruiting ties",
            Primary=new Color((byte)0,  (byte)33, (byte)165,(byte)255),   // Blue
            Secondary=new Color((byte)250,(byte)100,(byte)0, (byte)255) }, // Orange

        // ── Group of Five ─────────────────────────────────────────────────
        new() { Value="boise_st",   Label="Boise State",
            SubLabel="Group of Five  |  Rising  |  Strong culture, blue turf notoriety",
            Primary=new Color((byte)0,  (byte)56, (byte)168,(byte)255),   // Blue
            Secondary=new Color((byte)215,(byte)162,(byte)42, (byte)255) },// Orange

        new() { Value="coastal",    Label="Coastal Carolina",
            SubLabel="Group of Five  |  Rising  |  Recent national attention, building fast",
            Primary=new Color((byte)0,  (byte)103,(byte)127,(byte)255),   // Teal
            Secondary=new Color((byte)79, (byte)44, (byte)29, (byte)255) },// Bronze

        new() { Value="liberty",    Label="Liberty",
            SubLabel="Group of Five  |  Rising  |  Fast-growing program, independent schedule",
            Primary=new Color((byte)0,  (byte)49, (byte)127,(byte)255),   // Blue
            Secondary=new Color((byte)200,(byte)16, (byte)46, (byte)255) },// Red

        new() { Value="smu",        Label="SMU",
            SubLabel="Group of Five  |  Rising  |  Recently elevated, Dallas market access",
            Primary=new Color((byte)53, (byte)0,  (byte)95, (byte)255),   // Navy/Blue
            Secondary=new Color((byte)200,(byte)165,(byte)40, (byte)255) },// Gold

        new() { Value="toledo",     Label="Toledo",
            SubLabel="Group of Five  |  Steady  |  MAC stalwart, reliable regional network",
            Primary=new Color((byte)0,  (byte)65, (byte)35, (byte)255),   // Dark Green
            Secondary=new Color((byte)255,(byte)184,(byte)0, (byte)255) }, // Gold

        // ── FCS ───────────────────────────────────────────────────────────
        new() { Value="ndsu",       Label="North Dakota State",
            SubLabel="FCS  |  Dynasty  |  Most FCS titles, elite small-school culture",
            Primary=new Color((byte)0,  (byte)96, (byte)57, (byte)255),   // Bison green
            Secondary=new Color((byte)255,(byte)179,(byte)0, (byte)255) }, // Gold

        new() { Value="sac_state",  Label="Sacramento State",
            SubLabel="FCS  |  Competitive  |  West Coast network, development focus",
            Primary=new Color((byte)0,  (byte)56, (byte)101,(byte)255),   // Dark blue
            Secondary=new Color((byte)196,(byte)30, (byte)58, (byte)255) },// Gold/Red

        new() { Value="villanova",  Label="Villanova",
            SubLabel="FCS  |  Academic  |  Northeast network, player development reputation",
            Primary=new Color((byte)0,  (byte)45, (byte)114,(byte)255),   // Blue
            Secondary=new Color((byte)255,(byte)255,(byte)255,(byte)255) },// White

        // ── D2 ────────────────────────────────────────────────────────────
        new() { Value="tuskegee",   Label="Tuskegee",
            SubLabel="D2  |  HBCU  |  Rich tradition, strong alumni loyalty",
            Primary=new Color((byte)90, (byte)20, (byte)20, (byte)255),   // Crimson
            Secondary=new Color((byte)210,(byte)165,(byte)30, (byte)255) },// Gold

        new() { Value="slippery_r", Label="Slippery Rock",
            SubLabel="D2  |  Regional  |  Small staff, broad responsibility from week one",
            Primary=new Color((byte)0,  (byte)60, (byte)40, (byte)255),   // Green
            Secondary=new Color((byte)200,(byte)200,(byte)200,(byte)255) },// Gray

        // ── NFL ───────────────────────────────────────────────────────────
        new() { Value="nfl_kc",     Label="Kansas City Chiefs (Intern)",
            SubLabel="NFL Front Office  |  Dynasty staff  |  Pro path only, no recruiting",
            Primary=new Color((byte)227,(byte)24, (byte)55, (byte)255),   // Chiefs red
            Secondary=new Color((byte)255,(byte)184,(byte)28, (byte)255) },// Gold

        new() { Value="nfl_sf",     Label="San Francisco 49ers (Intern)",
            SubLabel="NFL Front Office  |  Scheme-heavy  |  Intelligence XP accelerated",
            Primary=new Color((byte)170,(byte)0,  (byte)0,  (byte)255),   // SF red
            Secondary=new Color((byte)173,(byte)153,(byte)93, (byte)255) },// Gold

        new() { Value="nfl_phi",    Label="Philadelphia Eagles (Intern)",
            SubLabel="NFL Front Office  |  Analytics  |  Data-driven environment",
            Primary=new Color((byte)0,  (byte)76, (byte)84, (byte)255),   // Midnight green
            Secondary=new Color((byte)165,(byte)172,(byte)175,(byte)255) },// Silver
    };

    // ── Lifecycle ─────────────────────────────────────────────────────────
    public override void OnEnter()
    {
        _draft.StartingRole = CoachingRole.GraduateAssistant;
        RebuildDropdown();
        BuildCurrentStep();
    }

    private void RebuildDropdown()
    {
        _schoolDropdown = new Dropdown(
            100, 260, 1060, Schools,
            placeholder: "Select a program...",
            onSelect: i => { _selectedSchool = i; BuildCurrentStep(); });
    }

    public override void Update(float delta)
    {
        _root.Update(delta);
        if (_step == CreationStep.Name)        HandleNameInput();
        if (_step == CreationStep.GradProgram) _schoolDropdown.Update(delta);
    }

    public override void Render()
    {
        // Draw field on all steps except Name and Confirm
        if (_step != CreationStep.Name && _step != CreationStep.Confirm)
            DrawField();
        _root.Render();
        if (_step == CreationStep.GradProgram) _schoolDropdown.Render();
    }

    // ── Field background ──────────────────────────────────────────────────
    private void DrawField()
    {
        var grassLight = new Color((byte)68,  (byte)130, (byte)62,  (byte)255);
        var grassDark  = new Color((byte)55,  (byte)108, (byte)50,  (byte)255);
        int sw = 1280 / 10;
        for (int i = 0; i < 10; i++)
            Raylib.DrawRectangle(i * sw, 0, sw, 720,
                i % 2 == 0 ? grassLight : grassDark);

        var lineCol = new Color((byte)255, (byte)255, (byte)255, (byte)130);
        var hashCol = new Color((byte)255, (byte)255, (byte)255, (byte)90);
        for (int i = 0; i <= 11; i++)
        {
            int y = i * 65;
            Raylib.DrawLineEx(
                new System.Numerics.Vector2(0, y),
                new System.Numerics.Vector2(1280, y),
                1f, lineCol);
        }
        for (int i = 0; i <= 11; i++)
        {
            int y = i * 65 + 32;
            Raylib.DrawLineEx(new System.Numerics.Vector2(420, y),
                new System.Numerics.Vector2(440, y), 1.5f, hashCol);
            Raylib.DrawLineEx(new System.Numerics.Vector2(840, y),
                new System.Numerics.Vector2(860, y), 1.5f, hashCol);
        }
        // Vignette
        for (int i = 0; i < 60; i++)
        {
            int alpha = 100 - (int)(i * 1.7f);
            if (alpha <= 0) break;
            Raylib.DrawRectangleLinesEx(
                new Rectangle(i, i, 1280 - i * 2, 720 - i * 2),
                1, new Color((byte)0, (byte)0, (byte)0, (byte)alpha));
        }
    }

    // ── Input ─────────────────────────────────────────────────────────────
    private void HandleNameInput()
    {
        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            var m = Raylib.GetMousePosition();
            if      (Hit(m, 100, 228, 280, 44)) { _activeField = NameField.First; BuildCurrentStep(); }
            else if (Hit(m, 400, 228, 280, 44)) { _activeField = NameField.Last;  BuildCurrentStep(); }
            else if (Hit(m, 700, 228, 140, 44)) { _activeField = NameField.Age;   BuildCurrentStep(); }
        }
        if (_activeField == NameField.None) return;

        if (Raylib.IsKeyPressed(KeyboardKey.Backspace))
        {
            if      (_activeField == NameField.First && _firstName.Length > 0) _firstName = _firstName[..^1];
            else if (_activeField == NameField.Last  && _lastName.Length  > 0) _lastName  = _lastName[..^1];
            else if (_activeField == NameField.Age   && _ageInput.Length  > 0) _ageInput  = _ageInput[..^1];
            BuildCurrentStep();
            return;
        }
        int key = Raylib.GetCharPressed();
        while (key > 0)
        {
            char c = (char)key;
            if      (_activeField == NameField.First && char.IsLetter(c) && _firstName.Length < 20) { _firstName += c; BuildCurrentStep(); }
            else if (_activeField == NameField.Last  && char.IsLetter(c) && _lastName.Length  < 20) { _lastName  += c; BuildCurrentStep(); }
            else if (_activeField == NameField.Age   && char.IsDigit(c)  && _ageInput.Length  <  2) { _ageInput  += c; BuildCurrentStep(); }
            key = Raylib.GetCharPressed();
        }
    }

    private static bool Hit(System.Numerics.Vector2 m, float x, float y, float w, float h)
        => m.X >= x && m.X <= x + w && m.Y >= y && m.Y <= y + h;

    // ── Step builder ──────────────────────────────────────────────────────
    private void BuildCurrentStep()
    {
        // For field steps — transparent root so field shows through
        var rootBg = (_step == CreationStep.Name || _step == CreationStep.Confirm)
            ? UIColors.Dark
            : new Color((byte)0, (byte)0, (byte)0, (byte)0);

        _root = new Panel(0, 0, 1280, 720, rootBg, null, 0);
        AddProgressBar();

        switch (_step)
        {
            case CreationStep.Name:        BuildNameStep();        break;
            case CreationStep.GradProgram: BuildGradStep();        break;
            case CreationStep.Specialty:   BuildSpecialtyStep();   break;
            case CreationStep.Personality: BuildPersonalityStep(); break;
            case CreationStep.Confirm:     BuildConfirmStep();     break;
        }
    }

    private void AddProgressBar()
    {
        // Solid bar so it reads on both light and field backgrounds
        string[] labels = { "NAME", "PROGRAM", "SPECIALTY", "PERSONALITY", "CONFIRM" };
        float w = 1280f / labels.Length;
        for (int i = 0; i < labels.Length; i++)
        {
            bool done = (int)_step > i, cur = (int)_step == i;
            var bg  = done ? new Color((byte)100, (byte)155, (byte)80,  (byte)255) :
                      cur  ? new Color((byte)240, (byte)235, (byte)215, (byte)255) :
                             new Color((byte)60,  (byte)90,  (byte)50,  (byte)200);
            var brd = cur  ? UIColors.Lime :
                      done ? UIColors.LimeDim :
                             new Color((byte)80, (byte)120, (byte)65, (byte)255);
            var txt = cur  ? UIColors.Lime :
                      done ? new Color((byte)240, (byte)255, (byte)230, (byte)255) :
                             new Color((byte)180, (byte)210, (byte)160, (byte)255);
            _root.Add(new Panel(i * w, 0, w, 36, bg, brd, 1));
            _root.Add(new Label(i * w + w / 2f, 10, labels[i], 11, txt, TextAlign.Center));
        }
        _root.Add(new Divider(0, 36, 1280,
            new Color((byte)60, (byte)90, (byte)50, (byte)255)));
    }

    // ── Step 1: Name ──────────────────────────────────────────────────────
    private void BuildNameStep()
    {
        // Light background — dark text
        _root.Add(new Label(100, 86,  "WHO ARE YOU?", 44, UIColors.Lime));
        _root.Add(new Label(100, 142,
            "Every great coaching career starts with a name.",
            17, UIColors.Steel));
        _root.Add(new Divider(100, 174, 1000, UIColors.Border));

        // First name
        _root.Add(new Label(100, 200, "FIRST NAME", 11, UIColors.Steel));
        bool fa = _activeField == NameField.First;
        _root.Add(new Panel(100, 218, 280, 44, UIColors.Panel,
            fa ? UIColors.Lime : UIColors.Border, 1));
        string fd = _firstName + (fa && Blink() ? "|" : "");
        _root.Add(new Label(113, 231,
            fd.Length > 0 ? fd : (fa ? "" : "First name"),
            fd.Length > 0 ? 20 : 16,
            fd.Length > 0 ? UIColors.Chalk : UIColors.Border));

        // Last name
        _root.Add(new Label(400, 200, "LAST NAME", 11, UIColors.Steel));
        bool la = _activeField == NameField.Last;
        _root.Add(new Panel(400, 218, 280, 44, UIColors.Panel,
            la ? UIColors.Lime : UIColors.Border, 1));
        string ld = _lastName + (la && Blink() ? "|" : "");
        _root.Add(new Label(413, 231,
            ld.Length > 0 ? ld : (la ? "" : "Last name"),
            ld.Length > 0 ? 20 : 16,
            ld.Length > 0 ? UIColors.Chalk : UIColors.Border));

        // Age
        _root.Add(new Label(700, 200, "AGE", 11, UIColors.Steel));
        bool aa = _activeField == NameField.Age;
        _root.Add(new Panel(700, 218, 140, 44, UIColors.Panel,
            aa ? UIColors.Lime : UIColors.Border, 1));
        string ad = _ageInput + (aa && Blink() ? "|" : "");
        _root.Add(new Label(713, 231,
            ad.Length > 0 ? ad : "28", 20, UIColors.Chalk));
        _root.Add(new Label(700, 268, "Ages 22-40 recommended", 11, UIColors.Border));

        _root.Add(new Label(100, 290, "Click a field to type.", 12, UIColors.Border));

        bool ok = _firstName.Trim().Length > 0
               && _lastName.Trim().Length > 0
               && int.TryParse(_ageInput, out int pa) && pa is >= 18 and <= 60;

        if (_firstName.Length > 0 && _lastName.Length > 0 && !ok)
            _root.Add(new Label(100, 315, "Enter a valid age (18-60).", 12, UIColors.Red));

        var btn = DarkPrimaryBtn(100, 360, "CONTINUE", () =>
        {
            if (!ok) return;
            _draft.FirstName = Cap(_firstName.Trim());
            _draft.LastName  = Cap(_lastName.Trim());
            _draft.Age       = int.Parse(_ageInput);
            _step = CreationStep.GradProgram;
            RebuildDropdown();
            BuildCurrentStep();
        });
        btn.NormalColor = ok
            ? new Color((byte)72, (byte)120, (byte)55, (byte)255)
            : UIColors.Panel;
        btn.BorderColor = ok ? UIColors.Lime : UIColors.Border;
        _root.Add(btn);
    }

    // ── Step 2: Grad Program ──────────────────────────────────────────────
    private void BuildGradStep()
    {
        // Semi-transparent overlay panel — white text on field
        _root.Add(new Panel(50, 46, 1180, 630,
            new Color((byte)20, (byte)20, (byte)15, (byte)185), UIColors.Border));

        _root.Add(new Label(100, 62, "YOUR GRADUATE PROGRAM", 40,
            new Color((byte)210, (byte)240, (byte)180, (byte)255)));
        _root.Add(new Label(100, 112,
            "Where you start shapes your early network, your region, and who picks up the phone.",
            16, new Color((byte)200, (byte)220, (byte)200, (byte)255)));
        _root.Add(new Divider(100, 140, 1080,
            new Color((byte)100, (byte)150, (byte)80, (byte)255)));

        _root.Add(new Label(100, 154, "SELECT A PROGRAM", 11,
            new Color((byte)150, (byte)200, (byte)130, (byte)255)));
        _root.Add(new Label(100, 170,
            "Programs are grouped by tier. Your starting network depends on who you choose.",
            13, new Color((byte)180, (byte)200, (byte)170, (byte)255)));

        // Dropdown rendered in Render() — space reserved here
        // Info panel
        if (_selectedSchool >= 0)
        {
            var opt = Schools[_selectedSchool];
            var parts = opt.SubLabel.Split("  |  ");

            _root.Add(new Panel(100, 318, 1060, 110,
                new Color((byte)30, (byte)65, (byte)25, (byte)220),
                new Color((byte)130, (byte)190, (byte)100, (byte)255), 1));

            _root.Add(new Label(118, 332, opt.Label, 22,
                new Color((byte)220, (byte)250, (byte)200, (byte)255)));
            for (int i = 0; i < parts.Length && i < 3; i++)
                _root.Add(new Label(118, 358 + i * 18, parts[i], 13,
                    new Color((byte)170, (byte)210, (byte)150, (byte)255)));

            string note = opt.Value.StartsWith("nfl")
                ? "You will never recruit. Your entire career path runs through the pro game."
                : opt.SubLabel.Contains("Power Four")
                ? "You will compete against hundreds of GA applicants. Your boss's brand is your brand."
                : opt.SubLabel.Contains("FCS") || opt.SubLabel.Contains("D2")
                ? "You coach real snaps in year one. Weakest network but fastest early technical growth."
                : "Faster path to responsibility. Smaller staff means broader early duties.";

            _root.Add(new Label(118, 412, note, 12,
                new Color((byte)140, (byte)180, (byte)120, (byte)255)));
        }
        else
        {
            _root.Add(new Panel(100, 318, 1060, 80,
                new Color((byte)25, (byte)50, (byte)20, (byte)180), UIColors.Border));
            _root.Add(new Label(120, 348,
                "Select a program above to see details.", 15,
                new Color((byte)160, (byte)200, (byte)140, (byte)255)));
        }
        
        // Back/Continue — blocked when dropdown is open
        var bk = new Button(100, 652, 160, 46, "< BACK",
            onClick: () =>
            {
                if (_schoolDropdown.IsOpen) return;
                _step = CreationStep.Name;
                BuildCurrentStep();
            }, fontSize: 15);
        bk.NormalColor = new Color((byte)30,  (byte)55,  (byte)22,  (byte)200);
        bk.HoverColor  = new Color((byte)50,  (byte)85,  (byte)38,  (byte)220);
        bk.BorderColor = new Color((byte)100, (byte)150, (byte)75,  (byte)255);
        bk.TextColor   = new Color((byte)200, (byte)235, (byte)175, (byte)255);
        _root.Add(bk);

        var nx = new Button(276, 652, 200, 46, "CONTINUE",
            onClick: () =>
            {
                if (_schoolDropdown.IsOpen || _selectedSchool < 0) return;
                _step = CreationStep.Specialty;
                BuildCurrentStep();
            }, fontSize: 16);
        nx.NormalColor = _selectedSchool >= 0
            ? new Color((byte)55,  (byte)110, (byte)40,  (byte)230)
            : new Color((byte)30,  (byte)55,  (byte)22,  (byte)150);
        nx.HoverColor  = new Color((byte)75,  (byte)140, (byte)55,  (byte)240);
        nx.BorderColor = _selectedSchool >= 0
            ? new Color((byte)140, (byte)210, (byte)100, (byte)255)
            : new Color((byte)70,  (byte)110, (byte)55,  (byte)180);
        nx.TextColor   = _selectedSchool >= 0
            ? new Color((byte)220, (byte)250, (byte)195, (byte)255)
            : new Color((byte)120, (byte)160, (byte)100, (byte)200);
        _root.Add(nx);
    }

    // ── Step 3: Specialty ─────────────────────────────────────────────────
    private void BuildSpecialtyStep()
    {
        // Overlay panel
        _root.Add(new Panel(50, 46, 1180, 630,
            new Color((byte)20, (byte)20, (byte)15, (byte)185), UIColors.Border));

        _root.Add(new Label(100, 62, "YOUR POSITION GROUP", 40,
            new Color((byte)210, (byte)240, (byte)180, (byte)255)));
        _root.Add(new Label(100, 112,
            "Your primary technical skill. You will grow others over time.\nThis is where you start and where you are known.",
            15, new Color((byte)190, (byte)215, (byte)175, (byte)255)));
        _root.Add(new Divider(100, 156, 1080,
            new Color((byte)100, (byte)150, (byte)80, (byte)255)));

        // Side selector
        _root.Add(new Label(100, 168, "SIDE OF THE BALL", 11,
            new Color((byte)150, (byte)200, (byte)130, (byte)255)));

        var sides = new[]
        {
            (CoachingSide.Offense,      "OFFENSE"),
            (CoachingSide.Defense,      "DEFENSE"),
            (CoachingSide.SpecialTeams, "SPECIAL TEAMS"),
        };
        for (int i = 0; i < sides.Length; i++)
        {
            var (side, lbl) = sides[i];
            bool sel = _draft.Side == side;
            var s = side;
            var btn = new Button(100 + i * 210, 184, 195, 38, lbl,
                onClick: () =>
                {
                    _draft.Side = s;
                    _draft.Specialty = s switch
                    {
                        CoachingSide.Offense => PositionGroup.Quarterback,
                        CoachingSide.Defense => PositionGroup.DefensiveBack,
                        _                    => PositionGroup.SpecialTeams
                    };
                    BuildCurrentStep();
                }, fontSize: 13);
            btn.NormalColor = sel
                ? new Color((byte)60, (byte)110, (byte)45, (byte)230)
                : new Color((byte)30, (byte)55, (byte)22, (byte)200);
            btn.HoverColor  = new Color((byte)60, (byte)110, (byte)45, (byte)230);
            btn.BorderColor = sel
                ? new Color((byte)150, (byte)220, (byte)110, (byte)255)
                : new Color((byte)80, (byte)120, (byte)60, (byte)255);
            btn.TextColor   = new Color((byte)210, (byte)245, (byte)185, (byte)255);
            _root.Add(btn);
        }

        // Groups
        _root.Add(new Label(100, 234, "POSITION GROUP", 11,
            new Color((byte)150, (byte)200, (byte)130, (byte)255)));

        var groups = GetGroups();
        for (int i = 0; i < groups.Length; i++)
        {
            var (grp, title, desc) = groups[i];
            bool sel = _draft.Specialty == grp;
            float y  = 250f + i * 64f;
            var g = grp;

            var btn = new Button(100, y, 840, 56, "",
                onClick: () => { _draft.Specialty = g; BuildCurrentStep(); });
            btn.NormalColor = sel
                ? new Color((byte)45, (byte)95, (byte)35, (byte)230)
                : new Color((byte)25, (byte)50, (byte)18, (byte)200);
            btn.HoverColor  = new Color((byte)45, (byte)95, (byte)35, (byte)230);
            btn.BorderColor = sel
                ? new Color((byte)150, (byte)220, (byte)110, (byte)255)
                : new Color((byte)70, (byte)110, (byte)55, (byte)200);
            _root.Add(btn);

            _root.Add(new Label(118, y + 8,
                title, 17, new Color((byte)225, (byte)250, (byte)205, (byte)255)));
            _root.Add(new Label(118, y + 32,
                desc,  12, new Color((byte)165, (byte)205, (byte)145, (byte)255)));
            if (sel)
                _root.Add(new Label(858, y + 16, "[+]", 15,
                    new Color((byte)180, (byte)230, (byte)140, (byte)255)));
        }

        // Skill preview
        _root.Add(new Panel(960, 184, 270, 340,
            new Color((byte)18, (byte)40, (byte)14, (byte)220),
            new Color((byte)90, (byte)140, (byte)70, (byte)255)));
        _root.Add(new Label(978, 198, "STARTING SKILLS", 11,
            new Color((byte)150, (byte)210, (byte)120, (byte)255)));
        _root.Add(new Divider(978, 216, 234,
            new Color((byte)80, (byte)130, (byte)60, (byte)255)));

        int py = 228;
        foreach (var (lbl, val) in GetSkillPreview())
        {
            _root.Add(new Label(978, py, lbl, 12,
                new Color((byte)185, (byte)220, (byte)160, (byte)255)));
            DrawMiniBar(1160, py + 2, val, 100,
                new Color((byte)80, (byte)130, (byte)60, (byte)255),
                new Color((byte)140, (byte)210, (byte)100, (byte)255));
            py += 22;
        }

        FieldBackContinue(
            back: () => { _step = CreationStep.GradProgram; RebuildDropdown(); BuildCurrentStep(); },
            next: () => { _step = CreationStep.Personality; _currentQuestion = 0; BuildCurrentStep(); }
        );
    }

    private (PositionGroup, string, string)[] GetGroups() =>
        _draft.Side == CoachingSide.Offense ? new[]
        {
            (PositionGroup.Quarterback,   "Quarterback",    "The most valuable coaching specialty in the sport."),
            (PositionGroup.WideReceiver,  "Wide Receiver",  "Route technique, releases, YAC."),
            (PositionGroup.RunningBack,   "Running Back",   "Vision, pass protection, backfield versatility."),
            (PositionGroup.TightEnd,      "Tight End",      "Blocking and receiving - a hybrid room."),
            (PositionGroup.OffensiveLine, "Offensive Line", "The deepest and most complex technical discipline."),
        }
        : _draft.Side == CoachingSide.Defense ? new[]
        {
            (PositionGroup.DefensiveLine,     "Defensive Line",     "Hand fighting, get-off, gap control."),
            (PositionGroup.EdgeRusher,        "Edge / Pass Rush",   "Bend, counters, setting the edge."),
            (PositionGroup.InsideLinebracker, "Inside Linebacker",  "Run fits, zone drops, blitz timing."),
            (PositionGroup.OutsideLinebacker, "Outside Linebacker", "Hybrid - rush and coverage."),
            (PositionGroup.DefensiveBack,     "Defensive Back",     "Press, zone, man. Highest market demand."),
        }
        : new[]
        {
            (PositionGroup.SpecialTeams, "Special Teams", "Coverage lanes, returns, the hidden yardage game."),
        };

    // ── Step 4: Personality ───────────────────────────────────────────────
    private void BuildPersonalityStep()
    {
        var q = _questions[_currentQuestion];

        // Solid light background — dark text for max contrast
        _root.Add(new Panel(0, 36, 1280, 684, UIColors.Dark, null, 0));

        // Header
        _root.Add(new Label(100, 52,
            $"QUESTION {_currentQuestion + 1} OF {_questions.Length}",
            12, UIColors.LimeDim));
        _root.Add(new Label(100, 70, "WHO ARE YOU AS A COACH?", 34, UIColors.Lime));
        _root.Add(new Divider(100, 112, 1080, UIColors.Border));

        // Scenario box — medium brown bg, dark text
        _root.Add(new Panel(100, 120, 1080, 72,
            new Color((byte)200, (byte)190, (byte)172, (byte)255), UIColors.Border));
        _root.Add(new Label(118, 130, "SCENARIO", 10,
            new Color((byte)90, (byte)75, (byte)55, (byte)255)));
        string sc  = q.Scenario;
        string sc1 = sc.Length > 120 ? sc[..120] : sc;
        string sc2 = sc.Length > 120 ? sc[120..].TrimStart() : "";
        _root.Add(new Label(118, 146, sc1, 13,
            new Color((byte)30, (byte)22, (byte)14, (byte)255)));
        if (sc2.Length > 0)
            _root.Add(new Label(118, 161,
                sc2.Length > 120 ? sc2[..120] : sc2, 13,
                new Color((byte)30, (byte)22, (byte)14, (byte)255)));

        // Question — large, near-black
        _root.Add(new Label(100, 204, q.Question, 21,
            new Color((byte)22, (byte)16, (byte)10, (byte)255)));
        _root.Add(new Divider(100, 232, 1080, UIColors.Border));

        // 4 answer cards
        for (int i = 0; i < q.Answers.Length; i++)
        {
            var   ans = q.Answers[i];
            float ay  = 242f + i * 104f;
            int   ci  = i;

            // Highlight if already answered
            bool answered = _questionAnswers.TryGetValue(_currentQuestion, out int prev)
                         && prev == i;

            var cardBg = answered
                ? new Color((byte)195, (byte)220, (byte)175, (byte)255)
                : new Color((byte)218, (byte)210, (byte)194, (byte)255);
            var cardBorder = answered ? UIColors.Lime : UIColors.Border;

            var btn = new Button(100, ay, 1060, 94, "",
                onClick: () =>
                {
                    // If changing a previous answer, reverse old axis changes
                    if (_questionAnswers.TryGetValue(_currentQuestion, out int oldAnswer))
                        ApplyAnswer(q.Answers[oldAnswer].AxisChanges, reverse: true);

                    ApplyAnswer(q.Answers[ci].AxisChanges);
                    _questionAnswers[_currentQuestion] = ci;
                    BuildCurrentStep();
                });
            btn.NormalColor = cardBg;
            btn.HoverColor  = new Color((byte)195, (byte)220, (byte)175, (byte)255);
            btn.BorderColor = cardBorder;
            _root.Add(btn);

            // Letter badge
            _root.Add(new Badge(118, ay + 30,
                ((char)('A' + i)).ToString(),
                new Color((byte)170, (byte)158, (byte)138, (byte)255),
                UIColors.Gold));

            // Answer text — near-black on cream
            string mt = ans.Text.Length > 90    ? ans.Text[..90]    + "..." : ans.Text;
            string st = ans.SubText.Length > 110 ? ans.SubText[..110] + "..." : ans.SubText;
            _root.Add(new Label(158, ay + 14, mt, 16,
                new Color((byte)20, (byte)14, (byte)8, (byte)255)));
            _root.Add(new Label(158, ay + 40, st, 13,
                new Color((byte)75, (byte)60, (byte)44, (byte)255)));
        }

        // ── Question navigation row ───────────────────────────────────────
        bool hasPrev    = _currentQuestion > 0;
        bool hasNext    = _currentQuestion < _questions.Length - 1;
        bool isAnswered   = _questionAnswers.ContainsKey(_currentQuestion);
        bool allDone    = _questionAnswers.Count == _questions.Length;

        // Back to previous question
        var prevBtn = new Button(100, 660, 180, 44,
            hasPrev ? "< PREV QUESTION" : "< BACK",
            onClick: () =>
            {
                if (_currentQuestion > 0)
                {
                    _currentQuestion--;
                    BuildCurrentStep();
                }
                else
                {
                    _step = CreationStep.Specialty;
                    BuildCurrentStep();
                }
            }, fontSize: 14);
        prevBtn.NormalColor = UIColors.Panel;
        prevBtn.BorderColor = UIColors.Border;
        prevBtn.TextColor   = UIColors.Chalk;
        _root.Add(prevBtn);

        // Progress dots — centered
        for (int i = 0; i < _questions.Length; i++)
        {
            float dx  = 640 + (i - _questions.Length / 2f) * 24;
            bool  ans = _questionAnswers.ContainsKey(i);
            bool  cur = i == _currentQuestion;
            var   dc  = cur ? UIColors.Lime :
                        ans ? UIColors.LimeDim : UIColors.Border;
            Raylib.DrawCircle((int)dx, 682, cur ? 6f : 4f, dc);
        }

        if (hasNext)
        {
            // Next question — only enabled if current question answered
            var nextBtn = new Button(970, 660, 210, 44,
                "NEXT QUESTION >",
                onClick: () =>
                {
                    if (!isAnswered) return;
                    _currentQuestion++;
                    BuildCurrentStep();
                }, fontSize: 14);
            nextBtn.NormalColor = isAnswered
                ? new Color((byte)72, (byte)120, (byte)55, (byte)255)
                : UIColors.Panel;
            nextBtn.BorderColor = isAnswered ? UIColors.Lime : UIColors.Border;
            nextBtn.TextColor   = isAnswered
                ? new Color((byte)230, (byte)248, (byte)210, (byte)255)
                : UIColors.Steel;
            _root.Add(nextBtn);

            if (!isAnswered)
                _root.Add(new Label(690, 666,
                    "Select an answer to continue.", 12, UIColors.Steel));
        }
        else
        {
            // Last question — show Finish
            var finishBtn = new Button(920, 660, 260, 44,
                "FINISH  >",
                onClick: () =>
                {
                    if (!allDone) return;
                    _step = CreationStep.Confirm;
                    BuildCurrentStep();
                }, fontSize: 16);
            finishBtn.NormalColor = allDone
                ? new Color((byte)72, (byte)120, (byte)55, (byte)255)
                : UIColors.Panel;
            finishBtn.BorderColor = allDone ? UIColors.Lime : UIColors.Border;
            finishBtn.TextColor   = allDone
                ? new Color((byte)230, (byte)248, (byte)210, (byte)255)
                : UIColors.Steel;
            _root.Add(finishBtn);

            if (!allDone)
                _root.Add(new Label(640, 666,
                    "Answer all questions to finish.", 12, UIColors.Steel));
        }
    }

    // ── Step 5: Confirm ───────────────────────────────────────────────────
    private void BuildConfirmStep()
    {
        _root.Add(new Label(100, 86, "YOUR COACHING PROFILE", 44, UIColors.Lime));
        _root.Add(new Divider(100, 138, 1080, UIColors.Border));

        // Identity panel
        _root.Add(new Panel(100, 154, 490, 210, UIColors.Panel, UIColors.Border));
        _root.Add(new Label(118, 168, "IDENTITY", 10, UIColors.LimeDim));
        _root.Add(new Label(118, 186, $"{_draft.FirstName} {_draft.LastName}",
            30, UIColors.Chalk));
        _root.Add(new Label(118, 228, $"Age {_draft.Age}", 15, UIColors.Steel));
        _root.Add(new Label(118, 250, "Graduate Assistant",  15, UIColors.Steel));
        _root.Add(new Label(118, 272, PGLabel(_draft.Specialty), 15, UIColors.Gold));
        string school = _selectedSchool >= 0 ? Schools[_selectedSchool].Label : "Unknown";
        _root.Add(new Divider(118, 300, 452, UIColors.Border));

        // School badge — team primary bg, secondary text
        Color schoolBg   = _selectedSchool >= 0
            ? Schools[_selectedSchool].Primary
            : new Color((byte)185, (byte)200, (byte)168, (byte)255);
        Color schoolText = _selectedSchool >= 0
            ? Schools[_selectedSchool].Secondary
            : UIColors.Lime;
        _root.Add(new Badge(118, 314, school.ToUpper(), schoolBg, schoolText));
        
        if (_draft.Personality.DerivedArchetype != "The Journeyman")
            _root.Add(new Label(288, 318,
                _draft.Personality.DerivedArchetype.ToUpper(),
                14, UIColors.Gold));

        // Personality axes
        _root.Add(new Panel(608, 154, 572, 210, UIColors.Panel, UIColors.Border));
        _root.Add(new Label(626, 168, "PERSONALITY", 10, UIColors.LimeDim));
        var p = _draft.Personality;
        DrawAxis(626, 192, "Control",   "Collab",      p.ControlAxis);
        DrawAxis(626, 218, "Process",   "Instinct",    p.ProcessAxis);
        DrawAxis(626, 244, "Player",    "Program",     p.LoyaltyAxis);
        DrawAxis(626, 270, "Emotional", "Even-Keeled", p.EmotionAxis);
        DrawAxis(626, 296, "Ambitious", "Builder",     p.AmbitionAxis);

        // Skills
        _root.Add(new Panel(100, 378, 490, 220, UIColors.Panel, UIColors.Border));
        _root.Add(new Label(118, 392, "STARTING SKILLS", 10, UIColors.LimeDim));
        int sy = 412;
        foreach (var (lbl, val) in GetSkillPreview())
        {
            _root.Add(new Label(118, sy, lbl, 13, UIColors.Steel));
            DrawMiniBar(360, sy + 2, val, 100, UIColors.Border, UIColors.LimeDim);
            sy += 22;
        }

        // Notes
        _root.Add(new Panel(608, 378, 572, 220, UIColors.Panel, UIColors.Border));
        _root.Add(new Label(626, 392, "WHAT LIES AHEAD", 10, UIColors.LimeDim));
        _root.Add(new Label(626, 412,
            "You are starting at the very bottom.\n\n" +
            "Your first two seasons are defined\n" +
            "by who you work under.\n\n" +
            "Your boss's reputation is your\n" +
            "reputation. Choose wisely.",
            14, UIColors.Steel));

        // Buttons
        var back = new Button(100, 648, 155, 46, "< BACK",
            onClick: () =>
            {
                _step = CreationStep.Personality;
                _currentQuestion = _questions.Length - 1;
                BuildCurrentStep();
            }, fontSize: 15);
        back.BorderColor = UIColors.Border;
        back.TextColor   = UIColors.Chalk;
        _root.Add(back);

        var start = DarkPrimaryBtn(270, 648, "BEGIN YOUR CAREER", StartCareer);
        start.Width = 280;
        _root.Add(start);
    }

    // ── Draw helpers ──────────────────────────────────────────────────────
    private void DrawAxis(float x, float y, string left, string right, int val)
    {
        _root.Add(new Label(x, y, left,  10, UIColors.Border));
        _root.Add(new Label(x + 440, y, right, 10, UIColors.Border, TextAlign.Right));
        Raylib.DrawRectangle((int)x + 82, (int)y + 1, 260, 8,
            new Color((byte)190, (byte)180, (byte)162, (byte)255));
        Raylib.DrawRectangle((int)x + 82, (int)y + 1,
            (int)(260 * val / 100f), 8, UIColors.LimeDim);
    }

    private void DrawMiniBar(float x, float y, int val, int max,
        Color track, Color fill)
    {
        Raylib.DrawRectangle((int)x, (int)y, 110, 8, track);
        Raylib.DrawRectangle((int)x, (int)y,
            (int)(110 * ((float)val / max)), 8, fill);
    }

    private Button DarkPrimaryBtn(float x, float y, string text, Action onClick)
    {
        var b = new Button(x, y, 220, 46, text, onClick, 17);
        b.NormalColor = new Color((byte)72,  (byte)120, (byte)55,  (byte)255);
        b.HoverColor  = new Color((byte)90,  (byte)145, (byte)68,  (byte)255);
        b.BorderColor = UIColors.Lime;
        b.TextColor   = new Color((byte)230, (byte)245, (byte)220, (byte)255);
        return b;
    }

    // Back/Continue buttons styled for the dark field overlay
    private void FieldBackContinue(Action back, Action next, bool nextOk = true)
    {
        var bk = new Button(100, 652, 160, 46, "< BACK",
            onClick: back, fontSize: 15);
        bk.NormalColor = new Color((byte)30,  (byte)55,  (byte)22,  (byte)200);
        bk.HoverColor  = new Color((byte)50,  (byte)85,  (byte)38,  (byte)220);
        bk.BorderColor = new Color((byte)100, (byte)150, (byte)75,  (byte)255);
        bk.TextColor   = new Color((byte)200, (byte)235, (byte)175, (byte)255);
        _root.Add(bk);

        var nx = new Button(276, 652, 200, 46, "CONTINUE",
            onClick: next, fontSize: 16);
        nx.NormalColor = nextOk
            ? new Color((byte)55,  (byte)110, (byte)40,  (byte)230)
            : new Color((byte)30,  (byte)55,  (byte)22,  (byte)150);
        nx.HoverColor  = new Color((byte)75,  (byte)140, (byte)55,  (byte)240);
        nx.BorderColor = nextOk
            ? new Color((byte)140, (byte)210, (byte)100, (byte)255)
            : new Color((byte)70,  (byte)110, (byte)55,  (byte)180);
        nx.TextColor   = nextOk
            ? new Color((byte)220, (byte)250, (byte)195, (byte)255)
            : new Color((byte)120, (byte)160, (byte)100, (byte)200);
        _root.Add(nx);
    }

    // ── Personality helpers ───────────────────────────────────────────────
    private void ApplyAnswer(Dictionary<string, int> changes, bool reverse = false)
    {
        var p = _draft.Personality;
        int sign = reverse ? -1 : 1;
        foreach (var (axis, d) in changes)
            switch (axis)
            {
                case "control":  p.ControlAxis  = Math.Clamp(p.ControlAxis  + d * sign, 0, 100); break;
                case "process":  p.ProcessAxis  = Math.Clamp(p.ProcessAxis  + d * sign, 0, 100); break;
                case "loyalty":  p.LoyaltyAxis  = Math.Clamp(p.LoyaltyAxis  + d * sign, 0, 100); break;
                case "emotion":  p.EmotionAxis  = Math.Clamp(p.EmotionAxis  + d * sign, 0, 100); break;
                case "ambition": p.AmbitionAxis = Math.Clamp(p.AmbitionAxis + d * sign, 0, 100); break;
            }
    }

    private List<(string, int)> GetSkillPreview() => new()
    {
        (PGLabel(_draft.Specialty), 12),
        ("Intelligence",  12),
        ("Charisma",      10),
        ("Leadership",    10),
        ("Composure",     10),
        ("Adaptability",  10),
        ("Recruiting",     2),
        ("Integrity",     50),
    };

    private void StartCareer()
    {
        var sk = _draft.Skills;
        switch (_draft.Specialty)
        {
            case PositionGroup.Quarterback:       sk.Quarterback       = 12; break;
            case PositionGroup.WideReceiver:      sk.WideReceiver      = 12; break;
            case PositionGroup.RunningBack:       sk.RunningBack       = 12; break;
            case PositionGroup.TightEnd:          sk.TightEnd          = 12; break;
            case PositionGroup.OffensiveLine:     sk.OffensiveLine     = 12; break;
            case PositionGroup.DefensiveLine:     sk.DefensiveLine     = 12; break;
            case PositionGroup.EdgeRusher:        sk.EdgeRusher        = 12; break;
            case PositionGroup.InsideLinebracker: sk.InsideLinebacker  = 12; break;
            case PositionGroup.OutsideLinebacker: sk.OutsideLinebacker = 12; break;
            case PositionGroup.DefensiveBack:     sk.DefensiveBack     = 12; break;
            case PositionGroup.SpecialTeams:      sk.SpecialTeams      = 12; break;
        }
        sk.Intelligence = 12;
        sk.Recruiting   = 2;

        GameState.Current.Coach     = _draft;
        GameState.Current.IsNewGame = false;

        Console.WriteLine(
            $"Career: {_draft.FullName} | Age {_draft.Age} | " +
            $"GA | {PGLabel(_draft.Specialty)} | " +
            $"{_draft.Personality.DerivedArchetype} | " +
            $"School: {(_selectedSchool >= 0 ? Schools[_selectedSchool].Label : "none")}");

        Engine.PopScreen();
    }

    private static string PGLabel(PositionGroup g) => g switch
    {
        PositionGroup.Quarterback       => "Quarterback",
        PositionGroup.WideReceiver      => "Wide Receiver",
        PositionGroup.RunningBack       => "Running Back",
        PositionGroup.TightEnd          => "Tight End",
        PositionGroup.OffensiveLine     => "Offensive Line",
        PositionGroup.DefensiveLine     => "Defensive Line",
        PositionGroup.EdgeRusher        => "Edge / Pass Rush",
        PositionGroup.InsideLinebracker => "Inside Linebacker",
        PositionGroup.OutsideLinebacker => "Outside Linebacker",
        PositionGroup.DefensiveBack     => "Defensive Back",
        PositionGroup.SpecialTeams      => "Special Teams",
        _ => g.ToString()
    };

    private static string Cap(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..].ToLower();

    private static bool Blink() => (int)(Raylib.GetTime() * 2) % 2 == 0;

    // ── Questions ─────────────────────────────────────────────────────────
    private static PersonalityQuestion[] BuildQuestions() => new[]
    {
        new PersonalityQuestion
        {
            Scenario = "First week on staff. The OC asks you to re-cut film from last week - not in your job description.",
            Question = "How do you respond?",
            Answers  = new[]
            {
                new PersonalityAnswer { Text = "Stay late without question. This is how you earn trust.",
                    SubText = "No complaint. You are here to prove yourself.",
                    AxisChanges = new() { { "process", -10 }, { "loyalty", +8 } } },
                new PersonalityAnswer { Text = "Stay late, but ask what the goal is so you can do it better.",
                    SubText = "You want to do good work, not just put in hours.",
                    AxisChanges = new() { { "process", -5 }, { "control", +5 } } },
                new PersonalityAnswer { Text = "Do it this time, but flag that you need clarity on your role.",
                    SubText = "Collaborative - but you need structure.",
                    AxisChanges = new() { { "control", +10 }, { "process", +5 } } },
                new PersonalityAnswer { Text = "Ask if someone else is better suited. This is not your specialty.",
                    SubText = "Your time is better spent on what you do best.",
                    AxisChanges = new() { { "ambition", -8 }, { "control", +8 } } },
            }
        },
        new PersonalityQuestion
        {
            Scenario = "Your best player gets into a fight at practice. HC wants a one-game suspension. You know he is dealing with serious issues at home.",
            Question = "What do you do?",
            Answers  = new[]
            {
                new PersonalityAnswer { Text = "Back the HC fully. The standard is the standard.",
                    SubText = "You do not negotiate rules based on circumstances.",
                    AxisChanges = new() { { "loyalty", +12 }, { "emotion", +8 } } },
                new PersonalityAnswer { Text = "Privately advocate for the player before the decision is final.",
                    SubText = "You go through channels, but you fight for your guy.",
                    AxisChanges = new() { { "loyalty", -8 }, { "control", +6 } } },
                new PersonalityAnswer { Text = "Ask the HC if you can handle it in-room before it goes formal.",
                    SubText = "Protect the player and the program.",
                    AxisChanges = new() { { "loyalty", -10 }, { "process", +6 } } },
                new PersonalityAnswer { Text = "Put the player's wellbeing first, even if it costs him the game.",
                    SubText = "His situation matters more than the result.",
                    AxisChanges = new() { { "loyalty", -15 }, { "emotion", -10 } } },
            }
        },
        new PersonalityQuestion
        {
            Scenario = "A rival program offers you the same role under a coordinator you have always wanted to learn from. Your HC just gave you more responsibility next season.",
            Question = "What do you do?",
            Answers  = new[]
            {
                new PersonalityAnswer { Text = "Stay. You gave your word for next season.",
                    SubText = "Loyalty is the foundation. The opportunity will return.",
                    AxisChanges = new() { { "ambition", +15 }, { "loyalty", +5 } } },
                new PersonalityAnswer { Text = "Have an honest conversation with your HC first.",
                    SubText = "Transparency matters even when it is uncomfortable.",
                    AxisChanges = new() { { "ambition", -5 }, { "emotion", -8 } } },
                new PersonalityAnswer { Text = "Take the job. Opportunities like this do not wait.",
                    SubText = "You have to build your career. No one else will.",
                    AxisChanges = new() { { "ambition", -15 }, { "loyalty", -8 } } },
                new PersonalityAnswer { Text = "Ask your HC if he can replicate what the new system would teach.",
                    SubText = "Maybe the answer is closer than you think.",
                    AxisChanges = new() { { "control", +8 }, { "process", +5 } } },
            }
        },
        new PersonalityQuestion
        {
            Scenario = "Your unit has its worst game of the season. Film session Monday. Players are visibly deflated.",
            Question = "How do you run the room?",
            Answers  = new[]
            {
                new PersonalityAnswer { Text = "Hard accountability. Name names. Hold the standard.",
                    SubText = "Comfort is the enemy of improvement.",
                    AxisChanges = new() { { "loyalty", +10 }, { "emotion", -8 } } },
                new PersonalityAnswer { Text = "Lead with corrections. Keep it technical, not personal.",
                    SubText = "The film is the film. Fix what is fixable.",
                    AxisChanges = new() { { "process", -10 }, { "emotion", +8 } } },
                new PersonalityAnswer { Text = "Open the floor. Let players talk before you do.",
                    SubText = "They know what happened. Let them own it.",
                    AxisChanges = new() { { "control", +10 }, { "loyalty", -6 } } },
                new PersonalityAnswer { Text = "Short session. Get them out. Fix it in practice.",
                    SubText = "Film torture does not fix the problem. Reps do.",
                    AxisChanges = new() { { "process", +8 }, { "emotion", +6 } } },
            }
        },
        new PersonalityQuestion
        {
            Scenario = "A major program reaches out informally about a coordinator opening. You are a position coach doing well. This would skip a logical step.",
            Question = "How do you approach it?",
            Answers  = new[]
            {
                new PersonalityAnswer { Text = "Express strong interest immediately.",
                    SubText = "You do not get jobs you do not pursue.",
                    AxisChanges = new() { { "ambition", -12 }, { "emotion", -8 } } },
                new PersonalityAnswer { Text = "Ask questions first. Understand the fit before committing.",
                    SubText = "A bad fit at the wrong time sets you back years.",
                    AxisChanges = new() { { "process", -8 }, { "control", +6 } } },
                new PersonalityAnswer { Text = "Talk to your mentor before doing anything.",
                    SubText = "Best decisions are made with trusted counsel.",
                    AxisChanges = new() { { "ambition", +8 }, { "control", +5 } } },
                new PersonalityAnswer { Text = "Pass. You are not ready and you know it.",
                    SubText = "A failed coordinator job is worse than waiting.",
                    AxisChanges = new() { { "ambition", +15 }, { "process", -6 } } },
            }
        },
    };
}

public class PersonalityQuestion
{
    public string Scenario { get; set; } = "";
    public string Question { get; set; } = "";
    public PersonalityAnswer[] Answers { get; set; } = Array.Empty<PersonalityAnswer>();
}

public class PersonalityAnswer
{
    public string Text    { get; set; } = "";
    public string SubText { get; set; } = "";
    public Dictionary<string, int> AxisChanges { get; set; } = new();
}
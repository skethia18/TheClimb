using Raylib_cs;
using System.Numerics;

namespace ClimbEngine.UI;

public class ScrollContainer : UIElement
{
    private readonly List<UIElement> _children = new();
    private float _scrollOffset = 0f;
    private float _contentHeight = 0f;
    private float _scrollSpeed = 40f;

    // How much padding between children when using AddStacked
    public float StackPadding { get; set; } = 12f;

    public ScrollContainer(float x, float y, float width, float height)
        : base(x, y, width, height) { }

    // Add a child at an explicit position
    public ScrollContainer Add(UIElement child)
    {
        _children.Add(child);
        RecalculateContentHeight();
        return this;
    }

    // Add children stacked vertically — automatically positions each one
    // below the previous. This is what you'll use 90% of the time.
    public ScrollContainer AddStacked(UIElement child)
    {
        child.X = X + child.X; // respect any X offset the child already has
        child.Y = Y + _contentHeight + StackPadding;
        _children.Add(child);
        _contentHeight += child.Height + StackPadding;
        return this;
    }

    private void RecalculateContentHeight()
    {
        if (_children.Count == 0) { _contentHeight = 0; return; }
        float top    = _children.Min(c => c.Y);
        float bottom = _children.Max(c => c.Y + c.Height);
        _contentHeight = bottom - top;
    }

    public override void Update(float delta)
    {
        if (!Visible) return;
        if (!IsHovered()) return;

        // Mouse wheel scroll
        float wheel = Raylib.GetMouseWheelMove();
        if (wheel != 0)
        {
            _scrollOffset -= wheel * _scrollSpeed;
            ClampScroll();
        }

        // Update children with scroll applied
        foreach (var child in _children)
            child.Update(delta);
    }

    public override void Render()
    {
        if (!Visible) return;

        // Begin scissor — clips anything outside our bounds
        Raylib.BeginScissorMode((int)X, (int)Y, (int)Width, (int)Height);

        foreach (var child in _children)
        {
            // Temporarily shift child Y by scroll offset for rendering
            float originalY = child.Y;
            child.Y -= _scrollOffset;
            child.Render();
            child.Y = originalY; // restore after render
        }

        Raylib.EndScissorMode();

        // Draw scrollbar if content exceeds container
        if (_contentHeight > Height)
            RenderScrollbar();

        // Draw border over the top so scissor doesn't cut it
        Raylib.DrawRectangleLinesEx(
            new Rectangle(X, Y, Width, Height),
            1, UIColors.Border
        );
    }

    private void RenderScrollbar()
    {
        float trackX     = X + Width - 6f;
        float trackY     = Y;
        float trackH     = Height;

        // Thumb size proportional to how much is visible
        float thumbRatio = Height / _contentHeight;
        float thumbH     = MathF.Max(thumbRatio * trackH, 30f);
        float thumbY     = trackY + (_scrollOffset / _contentHeight) * trackH;

        // Track
        Raylib.DrawRectangle(
            (int)trackX, (int)trackY,
            6, (int)trackH,
            UIColors.Panel
        );

        // Thumb
        Raylib.DrawRectangle(
            (int)trackX, (int)thumbY,
            6, (int)thumbH,
            UIColors.Border
        );
    }

    private void ClampScroll()
    {
        float maxScroll = MathF.Max(0, _contentHeight - Height);
        _scrollOffset = Math.Clamp(_scrollOffset, 0, maxScroll);
    }

    // Useful for resetting scroll position when re-entering a screen
    public void ResetScroll() => _scrollOffset = 0f;

    // How far through the content we've scrolled — useful for saving state
    public float ScrollProgress =>
        _contentHeight <= Height ? 0f : _scrollOffset / (_contentHeight - Height);
}
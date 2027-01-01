using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Microsoft.Maui.Primitives;

namespace BluOsNadRemote.App.Controls;

public static class ContentButtonLayout
{
    public static Thickness GetInset(IContentButton button) =>
        button.Padding + Math.Max(0, button.StrokeThickness);

    public static Size Measure(IContentButton button, double widthConstraint, double heightConstraint)
    {
        var inset = GetInset(button);
        var contentWidth = ResolveContentConstraint(widthConstraint, button.Width,
            button.MinimumWidth, button.MaximumWidth);
        var contentHeight = ResolveContentConstraint(heightConstraint, button.Height,
            button.MinimumHeight, button.MaximumHeight);

        var content = button.Content;
        var measured = Size.Zero;
        if (content is not null && content.Visibility != Visibility.Collapsed)
        {
            measured = content.Measure(
                Math.Max(0, contentWidth - inset.HorizontalThickness),
                Math.Max(0, contentHeight - inset.VerticalThickness));
        }

        var outer = new Size(measured.Width + inset.HorizontalThickness,
            measured.Height + inset.VerticalThickness);
        return new Size(
            Math.Max(0, LayoutManager.ResolveConstraints(widthConstraint, button.Width,
                outer.Width, button.MinimumWidth, button.MaximumWidth)),
            Math.Max(0, LayoutManager.ResolveConstraints(heightConstraint, button.Height,
                outer.Height, button.MinimumHeight, button.MaximumHeight)));
    }

    static double ResolveContentConstraint(double external, double requested, double minimum, double maximum)
    {
        var desired = Dimension.IsExplicitSet(requested) ? requested : external;
        return LayoutManager.ResolveConstraints(external, requested, desired, minimum, maximum);
    }

    public static Rect Arrange(IContentButton button, Rect bounds)
    {
        var content = button.Content;
        if (content is null)
            return Rect.Zero;

        var inset = GetInset(button);
        var inner = new Rect(bounds.X + inset.Left, bounds.Y + inset.Top,
            Math.Max(0, bounds.Width - inset.HorizontalThickness),
            Math.Max(0, bounds.Height - inset.VerticalThickness));
        _ = content.ComputeDesiredSize(inner.Width, inner.Height);
        var frame = content.ComputeFrame(inner);
        content.Arrange(frame);
        return frame;
    }
}
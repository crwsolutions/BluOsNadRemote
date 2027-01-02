#if IOS || MACCATALYST
using BluOsNadRemote.App.Controls;
using MauiColor = Microsoft.Maui.Graphics.Color;
using MauiRect = Microsoft.Maui.Graphics.Rect;
using MauiSize = Microsoft.Maui.Graphics.Size;
using MauiSolidColorPaint = Microsoft.Maui.Graphics.SolidPaint;
using UIKit;
using CoreGraphics;
using Microsoft.Maui.Platform;

namespace BluOsNadRemote.App.Platforms.Apple;

public class MauiContentButton : UIButton
{
    readonly UIView _contentHost;
    readonly UIColor? _defaultBackground;
    readonly CGColor? _defaultBorderColor;
    readonly nfloat _defaultBorderWidth;
    readonly nfloat _defaultCornerRadius;

    public IContentButton? CrossPlatformLayout { get; set; }
    public event EventHandler? RemovedFromWindow;

    double _lastArrangedW = -1, _lastArrangedH = -1;

    public MauiContentButton() : base(UIButtonType.System)
    {
        ClipsToBounds = true;
        IsAccessibilityElement = true;
        SetTitle(string.Empty, UIControlState.Normal);

        _defaultBackground = BackgroundColor;
        _defaultBorderColor = Layer.BorderColor;
        _defaultBorderWidth = Layer.BorderWidth;
        _defaultCornerRadius = Layer.CornerRadius;

        _contentHost = new UIView
        {
            UserInteractionEnabled = false,
            IsAccessibilityElement = false,
            AccessibilityElementsHidden = true
        };
        AddSubview(_contentHost);
    }

    public void SetContent(UIView? content)
    {
        foreach (var child in _contentHost.Subviews)
            child.RemoveFromSuperview();
        if (content is null)
            return;

        content.RemoveFromSuperview();
        _contentHost.AddSubview(content);
        SetNeedsLayout();
    }

    public void UpdateBackground(MauiSolidColorPaint? paint) =>
        BackgroundColor = paint is null ? _defaultBackground : paint.Color.ToPlatform();

    public void UpdateChrome(MauiColor? color, double width, int cornerRadius)
    {
        Layer.BorderColor = color?.ToPlatform().CGColor ?? _defaultBorderColor;
        Layer.BorderWidth = width < 0 ? _defaultBorderWidth : (nfloat)width;
        Layer.CornerRadius = cornerRadius < 0 ? _defaultCornerRadius : cornerRadius;
        SetNeedsLayout();
    }

    public override CGSize SizeThatFits(CGSize size)
    {
        var desired = CrossPlatformLayout?.CrossPlatformMeasure(size.Width, size.Height) ?? MauiSize.Zero;
        // UIKit sizes this button through its intrinsic measurement and never drives
        // LayoutSubviews, so arrange the hosted content from here (guarded, see ArrangeContent).
        ArrangeContent(desired.Width, desired.Height);
        return new CGSize(desired.Width, desired.Height);
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        // Fallback for layout passes UIKit does drive (e.g. rotation); SizeThatFits is the
        // reliable trigger on iOS.
        ArrangeContent(Bounds.Width, Bounds.Height);
    }

    // Arranges the hosted content into the padded bounds for the given button size.
    // MAUI's virtual-view Arrange does not propagate the frame to the hosted platform view
    // on iOS, so set it explicitly and force the content layout pass to run, otherwise the
    // content's children land at the top-left corner. Guarded on size change to break any
    // measure loop triggered by arranging.
    void ArrangeContent(double width, double height)
    {
        if (Math.Abs(width - _lastArrangedW) <= 0.5 && Math.Abs(height - _lastArrangedH) <= 0.5)
            return;
        _lastArrangedW = width;
        _lastArrangedH = height;

        var pb = CrossPlatformLayout;
        if (pb is null)
            return;

        var inset = ContentButtonLayout.GetInset(pb);
        var inner = new MauiRect(inset.Left, inset.Top,
            Math.Max(0, width - inset.HorizontalThickness),
            Math.Max(0, height - inset.VerticalThickness));

        _contentHost.Frame = new CGRect(0, 0, (nfloat)width, (nfloat)height);
        pb.CrossPlatformArrange(new MauiRect(0, 0, width, height));

        foreach (var pv in _contentHost.Subviews)
        {
            pv.Frame = new CGRect((nfloat)inner.X, (nfloat)inner.Y, (nfloat)inner.Width, (nfloat)inner.Height);
            pv.SetNeedsLayout();
            pv.LayoutIfNeeded();
        }

        _contentHost.LayoutIfNeeded();
    }

    public override void WillMoveToWindow(UIWindow? newWindow)
    {
        if (newWindow is null && Window is not null)
            RemovedFromWindow?.Invoke(this, EventArgs.Empty);
        base.WillMoveToWindow(newWindow);
    }
}
#endif
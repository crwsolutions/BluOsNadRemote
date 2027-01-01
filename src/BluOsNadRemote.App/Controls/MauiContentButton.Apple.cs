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
        return new CGSize(desired.Width, desired.Height);
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        _contentHost.Frame = Bounds;
        CrossPlatformLayout?.CrossPlatformArrange(new MauiRect(0, 0, Bounds.Width, Bounds.Height));
    }

    public override void WillMoveToWindow(UIWindow? newWindow)
    {
        if (newWindow is null && Window is not null)
            RemovedFromWindow?.Invoke(this, EventArgs.Empty);
        base.WillMoveToWindow(newWindow);
    }
}
#endif
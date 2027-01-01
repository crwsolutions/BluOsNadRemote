#if IOS || MACCATALYST
using BluOsNadRemote.App.Controls;
using BluOsNadRemote.App.Platforms.Apple;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using UIKit;

namespace BluOsNadRemote.App.Handlers;

public partial class ContentButtonHandler
{
    IContentButton? _touchTarget;

    void ConnectPlatform(MauiContentButton nativeView)
    {
        nativeView.CrossPlatformLayout = VirtualView;
        nativeView.TouchDown += OnTouchDown;
        nativeView.TouchUpInside += OnTouchUpInside;
        nativeView.TouchUpOutside += OnTouchCancelled;
        nativeView.TouchCancel += OnTouchCancelled;
        nativeView.PrimaryActionTriggered += OnPrimaryActionTriggered;
        nativeView.RemovedFromWindow += OnRemovedFromWindow;
    }

    void DisconnectPlatform(MauiContentButton nativeView)
    {
        CancelPlatformPress();
        nativeView.TouchDown -= OnTouchDown;
        nativeView.TouchUpInside -= OnTouchUpInside;
        nativeView.TouchUpOutside -= OnTouchCancelled;
        nativeView.TouchCancel -= OnTouchCancelled;
        nativeView.PrimaryActionTriggered -= OnPrimaryActionTriggered;
        nativeView.RemovedFromWindow -= OnRemovedFromWindow;
        nativeView.SetContent(null);
        nativeView.CrossPlatformLayout = null;
    }

    void UpdatePlatformContent(MauiContentButton nativeView, IContentButton view, IMauiContext context)
    {
        var child = GetContentHandler(view, context);
        nativeView.SetContent(child?.PlatformView as UIView);
    }

    void CancelPlatformPress()
    {
        var target = _touchTarget;
        _touchTarget = null;
        target?.SetPressed(false);
    }

    void OnTouchDown(object? sender, EventArgs e)
    {
        if (VirtualView is { IsEffectivelyEnabled: true } target && _touchTarget is null)
        {
            _touchTarget = target;
            target.SetPressed(true);
        }
    }

    void OnTouchUpInside(object? sender, EventArgs e)
    {
        var target = _touchTarget;
        _touchTarget = null;
        target?.SetPressed(false);
    }

    void OnPrimaryActionTriggered(object? sender, EventArgs e)
    {
        var target = _touchTarget ?? VirtualView;
        _touchTarget = null;
        target?.SetPressed(false);
        if (target is not null && target.IsEffectivelyEnabled
            && ReferenceEquals(VirtualView, target) && ReferenceEquals(PlatformView, sender))
            target.Activate();
    }

    void OnTouchCancelled(object? sender, EventArgs e) => CancelPlatformPress();
    void OnRemovedFromWindow(object? sender, EventArgs e) => CancelPlatformPress();
}
#endif
#if ANDROID
using Android.Views;
using NativeView = Android.Views.View;
using BluOsNadRemote.App.Controls;
using BluOsNadRemote.App.Platforms.Android;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;

namespace BluOsNadRemote.App.Handlers;

public partial class ContentButtonHandler
{
    IContentButton? _touchTarget;
    IContentButton? _keyTarget;
    Keycode? _activationKey;

    void ConnectPlatform(MauiContentButton nativeView)
    {
        nativeView.CrossPlatformLayout = VirtualView;
        nativeView.Click += OnNativeClick;
        nativeView.Touch += OnNativeTouch;
        nativeView.FocusChange += OnFocusChanged;
        nativeView.DetachedFromWindow += OnDetachedFromWindow;
        nativeView.ActivationKeyDown += OnActivationKeyDown;
        nativeView.ActivationKeyUp += OnActivationKeyUp;
    }

    void DisconnectPlatform(MauiContentButton nativeView)
    {
        CancelPlatformPress();
        nativeView.Click -= OnNativeClick;
        nativeView.Touch -= OnNativeTouch;
        nativeView.FocusChange -= OnFocusChanged;
        nativeView.DetachedFromWindow -= OnDetachedFromWindow;
        nativeView.ActivationKeyDown -= OnActivationKeyDown;
        nativeView.ActivationKeyUp -= OnActivationKeyUp;
        nativeView.SetContent(null);
        nativeView.CrossPlatformLayout = null;
    }

    void UpdatePlatformContent(MauiContentButton nativeView, IContentButton view, IMauiContext context)
    {
        var child = GetContentHandler(view, context);
        nativeView.SetContent(child?.PlatformView as global::Android.Views.View);
    }

    void CancelPlatformPress()
    {
        var touch = _touchTarget;
        var key = _keyTarget;
        _touchTarget = null;
        _keyTarget = null;
        _activationKey = null;
        touch?.SetPressed(false);
        if (!ReferenceEquals(touch, key))
            key?.SetPressed(false);
    }

    void OnNativeTouch(object? sender, NativeView.TouchEventArgs e)
    {
        if (sender is not MauiContentButton nativeView)
            return;

        var motion = e.Event;
        if (motion is null)
        {
            e.Handled = true;
            return;
        }

        switch (motion.ActionMasked)
        {
            case MotionEventActions.Down:
                if (VirtualView is { IsEffectivelyEnabled: true } target && _touchTarget is null)
                {
                    _touchTarget = target;
                    target.SetPressed(true);
                }
                e.Handled = true;
                break;
            case MotionEventActions.Up:
            {
                var releaseTarget = _touchTarget;
                _touchTarget = null;
                var inside = motion.GetX() >= 0 && motion.GetY() >= 0
                    && motion.GetX() < nativeView.Width && motion.GetY() < nativeView.Height;
                nativeView.CancelPendingInputEvents();
                releaseTarget?.SetPressed(false);
                if (inside && releaseTarget is not null && ReferenceEquals(VirtualView, releaseTarget)
                    && ReferenceEquals(PlatformView, nativeView) && releaseTarget.IsEffectivelyEnabled)
                    releaseTarget.Activate();
                e.Handled = true;
                break;
            }
            case MotionEventActions.Cancel:
                CancelPlatformPress();
                e.Handled = true;
                break;
        }
    }

    void OnNativeClick(object? sender, EventArgs e)
    {
        var target = VirtualView;
        if (target is null || !target.IsEffectivelyEnabled)
            return;
        target.Activate();
    }

    void OnFocusChanged(object? sender, NativeView.FocusChangeEventArgs e)
    {
        if (!e.HasFocus)
            CancelPlatformPress();
    }

    void OnDetachedFromWindow(object? sender, EventArgs e) => CancelPlatformPress();

    void OnActivationKeyDown(object? sender, ContentButtonKeyEventArgs e)
    {
        if (VirtualView is not { IsEffectivelyEnabled: true } target)
            return;

        if (_keyTarget is null)
        {
            _activationKey = e.KeyCode;
            _keyTarget = target;
            target.SetPressed(true);
        }
        e.Handled = true;
    }

    void OnActivationKeyUp(object? sender, ContentButtonKeyEventArgs e)
    {
        if (_activationKey != e.KeyCode)
            return;

        var target = _keyTarget;
        _activationKey = null;
        _keyTarget = null;
        target?.SetPressed(false);
        if (target is not null && ReferenceEquals(VirtualView, target)
            && sender is MauiContentButton nativeView && ReferenceEquals(PlatformView, nativeView)
            && target.IsEffectivelyEnabled)
            target.Activate();
        e.Handled = true;
    }
}
#endif
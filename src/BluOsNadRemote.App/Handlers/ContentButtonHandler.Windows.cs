#if WINDOWS
using BluOsNadRemote.App.Controls;
using BluOsNadRemote.App.Platforms.Windows;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace BluOsNadRemote.App.Handlers;

public partial class ContentButtonHandler
{
    IContentButton? _pointerTarget;
    IContentButton? _keyTarget;
    bool _suppressNextNativeClick;
    PointerEventHandler? _pointerPressedHandler;
    PointerEventHandler? _pointerReleasedHandler;
    PointerEventHandler? _pointerCancelledHandler;
    PointerEventHandler? _pointerCaptureLostHandler;

    void ConnectPlatform(MauiContentButton nativeView)
    {
        nativeView.CrossPlatformLayout = VirtualView;
        _pointerPressedHandler = OnPointerPressed;
        _pointerReleasedHandler = OnPointerReleased;
        _pointerCancelledHandler = OnPointerCancelled;
        _pointerCaptureLostHandler = OnPointerCaptureLost;
        nativeView.Click += OnNativeClick;
        nativeView.AddHandler(UIElement.PointerPressedEvent, _pointerPressedHandler, true);
        nativeView.AddHandler(UIElement.PointerReleasedEvent, _pointerReleasedHandler, true);
        nativeView.AddHandler(UIElement.PointerCanceledEvent, _pointerCancelledHandler, true);
        nativeView.AddHandler(UIElement.PointerCaptureLostEvent, _pointerCaptureLostHandler, true);
        nativeView.KeyDown += OnKeyDown;
        nativeView.KeyUp += OnKeyUp;
        nativeView.LostFocus += OnLostFocus;
        nativeView.Unloaded += OnUnloaded;
        nativeView.IsEnabledChanged += OnNativeEnabledChanged;
    }

    void DisconnectPlatform(MauiContentButton nativeView)
    {
        CancelPlatformPress();
        nativeView.Click -= OnNativeClick;
        nativeView.RemoveHandler(UIElement.PointerPressedEvent, _pointerPressedHandler);
        nativeView.RemoveHandler(UIElement.PointerReleasedEvent, _pointerReleasedHandler);
        nativeView.RemoveHandler(UIElement.PointerCanceledEvent, _pointerCancelledHandler);
        nativeView.RemoveHandler(UIElement.PointerCaptureLostEvent, _pointerCaptureLostHandler);
        _pointerPressedHandler = null;
        _pointerReleasedHandler = null;
        _pointerCancelledHandler = null;
        _pointerCaptureLostHandler = null;
        nativeView.KeyDown -= OnKeyDown;
        nativeView.KeyUp -= OnKeyUp;
        nativeView.LostFocus -= OnLostFocus;
        nativeView.Unloaded -= OnUnloaded;
        nativeView.IsEnabledChanged -= OnNativeEnabledChanged;
        nativeView.SetContent(null);
        nativeView.CrossPlatformLayout = null;
    }

    void UpdatePlatformContent(MauiContentButton nativeView, IContentButton view, IMauiContext context)
    {
        nativeView.CrossPlatformLayout = view;
        var child = GetContentHandler(view, context);
        nativeView.SetContent(child?.PlatformView as UIElement);
    }

    void CancelPlatformPress()
    {
        var pointer = _pointerTarget;
        var key = _keyTarget;
        _pointerTarget = null;
        _keyTarget = null;
        pointer?.SetPressed(false);
        if (!ReferenceEquals(pointer, key))
            key?.SetPressed(false);
    }

    void OnPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var point = e.GetCurrentPoint((UIElement)sender);
        if (e.Pointer.PointerDeviceType == PointerDeviceType.Mouse
            && !point.Properties.IsLeftButtonPressed)
            return;

        if (VirtualView is { IsEffectivelyEnabled: true } target && _pointerTarget is null)
        {
            _pointerTarget = target;
            target.SetPressed(true);
        }
    }

    void OnPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        var target = _pointerTarget;
        _pointerTarget = null;
        target?.SetPressed(false);

        if (target is null || !target.IsEffectivelyEnabled
            || !ReferenceEquals(VirtualView, target) || PlatformView is not MauiContentButton nativeView)
            return;

        var position = e.GetCurrentPoint(nativeView).Position;
        if (position.X < 0 || position.Y < 0
            || position.X >= nativeView.ActualWidth || position.Y >= nativeView.ActualHeight)
            return;

        target.Activate();
        _suppressNextNativeClick = true;
        nativeView.DispatcherQueue.TryEnqueue(() => _suppressNextNativeClick = false);
    }

    void OnPointerCancelled(object sender, PointerRoutedEventArgs e) => ReleasePointerTarget();
    void OnPointerCaptureLost(object sender, PointerRoutedEventArgs e) => ReleasePointerTarget();

    void ReleasePointerTarget()
    {
        var target = _pointerTarget;
        _pointerTarget = null;
        target?.SetPressed(false);
    }

    void OnNativeClick(object sender, RoutedEventArgs e)
    {
        if (_suppressNextNativeClick)
        {
            _suppressNextNativeClick = false;
            return;
        }

        var target = _pointerTarget ?? _keyTarget ?? VirtualView;
        _pointerTarget = null;
        _keyTarget = null;
        target?.SetPressed(false);
        if (target is not null && target.IsEffectivelyEnabled
            && ReferenceEquals(VirtualView, target) && PlatformView is not null)
            target.Activate();
    }

    void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key is not (VirtualKey.Space or VirtualKey.Enter))
            return;
        if (VirtualView is { IsEffectivelyEnabled: true } target && _keyTarget is null)
        {
            _keyTarget = target;
            target.SetPressed(true);
        }
    }

    void OnKeyUp(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key is not (VirtualKey.Space or VirtualKey.Enter))
            return;
        var target = _keyTarget;
        _keyTarget = null;
        target?.SetPressed(false);
    }

    void OnLostFocus(object sender, RoutedEventArgs e) => CancelPlatformPress();
    void OnUnloaded(object sender, RoutedEventArgs e) => CancelPlatformPress();

    void OnNativeEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false)
            CancelPlatformPress();
    }
}
#endif
#if ANDROID
using MauiContentButton = BluOsNadRemote.App.Platforms.Android.MauiContentButton;
using PlatformView = BluOsNadRemote.App.Platforms.Android.MauiContentButton;
#elif IOS || MACCATALYST
using MauiContentButton = BluOsNadRemote.App.Platforms.Apple.MauiContentButton;
using PlatformView = BluOsNadRemote.App.Platforms.Apple.MauiContentButton;
#elif WINDOWS
using MauiContentButton = BluOsNadRemote.App.Platforms.Windows.MauiContentButton;
using PlatformView = Microsoft.UI.Xaml.Controls.Button;
#else
using PlatformView = System.Object;
#endif

using BluOsNadRemote.App.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;

namespace BluOsNadRemote.App.Handlers;

public partial class ContentButtonHandler : ViewHandler<IContentButton, PlatformView>
{
    IElement? _ownedContentElement;
    IViewHandler? _ownedContentHandler;

    public ContentButtonHandler() : base(Mapper)
    {
    }

    public static PropertyMapper<IContentButton, ContentButtonHandler> Mapper =
        new PropertyMapper<IContentButton, ContentButtonHandler>(ViewHandler.ViewMapper)
        {
            [nameof(IContentButton.Content)] = MapContent,
            [nameof(IContentButton.Background)] = MapBackground,
            [nameof(IContentButton.IsEnabled)] = MapEnabled,
            [nameof(IContentButton.IsCommandEnabled)] = MapEnabled,
            [nameof(IButtonStroke.StrokeColor)] = MapChrome,
            [nameof(IContentButton.StrokeThickness)] = MapChrome,
            [nameof(IContentButton.CornerRadius)] = MapChrome,
            [nameof(IContentButton.IsPressed)] = MapPressed,
            [nameof(IContentButton.Semantics)] = MapSemantics,
        };

    static void MapContent(ContentButtonHandler handler, IContentButton view) => handler.UpdateContent(view);
    static void MapBackground(ContentButtonHandler handler, IContentButton view) => handler.UpdateBackground(view);
    static void MapChrome(ContentButtonHandler handler, IContentButton view) => handler.UpdateChrome(view);
    static void MapEnabled(ContentButtonHandler handler, IContentButton view) => handler.UpdateEnabled(view);
    static void MapPressed(ContentButtonHandler handler, IContentButton view) => handler.UpdatePressed(view);
    static void MapSemantics(ContentButtonHandler handler, IContentButton view) => handler.UpdateSemantics(view);

    protected override PlatformView CreatePlatformView()
    {
#if ANDROID
        return new MauiContentButton(Context);
#elif IOS || MACCATALYST
        return new MauiContentButton();
#elif WINDOWS
        var nativeView = new MauiContentButton();
        nativeView.CrossPlatformLayout = VirtualView;
        return nativeView;
#else
        return new object();
#endif
    }

    public override void SetVirtualView(IView view)
    {
        base.SetVirtualView(view);
#if WINDOWS
        if (view is IContentButton button && PlatformView is MauiContentButton nativeView)
            nativeView.CrossPlatformLayout = button;
#endif
    }

    protected override void ConnectHandler(PlatformView platformView)
    {
        base.ConnectHandler(platformView);
#if ANDROID
        ConnectPlatform(platformView);
#elif IOS || MACCATALYST
        ConnectPlatform(platformView);
#elif WINDOWS
        if (platformView is not MauiContentButton nativeView)
            throw new InvalidOperationException("ContentButtonHandler requires its native Button subclass.");
        ConnectPlatform(nativeView);
#endif
        if (VirtualView is { } view)
        {
            UpdateContent(view);
            UpdateBackground(view);
            UpdateChrome(view);
            UpdateEnabled(view);
            UpdateSemantics(view);
        }
    }

    protected override void DisconnectHandler(PlatformView platformView)
    {
        var oldView = VirtualView;
        oldView?.SetPressed(false);
#if ANDROID
        DisconnectPlatform(platformView);
#elif IOS || MACCATALYST
        DisconnectPlatform(platformView);
#elif WINDOWS
        if (platformView is MauiContentButton nativeView)
            DisconnectPlatform(nativeView);
#endif
        ReleaseOwnedContentHandler();
        if (ReferenceEquals(VirtualView, oldView))
            base.DisconnectHandler(platformView);
    }

    protected IViewHandler? GetContentHandler(IContentButton view, IMauiContext context)
    {
        if (view.Content is not IElement element)
        {
            ReleaseOwnedContentHandler();
            return null;
        }

        if (_ownedContentElement is not null && !ReferenceEquals(_ownedContentElement, element))
            ReleaseOwnedContentHandler();

        if (element.Handler is IViewHandler existingHandler)
            return existingHandler;

        if (context.Handlers.GetHandler(element.GetType()) is not IViewHandler handler)
            return null;

        handler.SetMauiContext(context);
        handler.SetVirtualView(element);
        _ownedContentElement = element;
        _ownedContentHandler = handler;
        return handler;
    }

    void ReleaseOwnedContentHandler()
    {
        var element = _ownedContentElement;
        var handler = _ownedContentHandler;
        _ownedContentElement = null;
        _ownedContentHandler = null;

        if (handler is null)
            return;

        handler.DisconnectHandler();
        if (element is not null && ReferenceEquals(element.Handler, handler))
            element.Handler = null;
    }

    void UpdateContent(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null || MauiContext is null)
            return;

#if ANDROID
        UpdatePlatformContent(PlatformView, view, MauiContext);
#elif IOS || MACCATALYST
        UpdatePlatformContent(PlatformView, view, MauiContext);
#elif WINDOWS
        if (PlatformView is MauiContentButton nativeView)
            UpdatePlatformContent(nativeView, view, MauiContext);
#endif
    }

    void UpdateBackground(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null)
            return;
#if ANDROID
        PlatformView.UpdateBackground(view.Background as Microsoft.Maui.Graphics.SolidPaint);
#elif IOS || MACCATALYST
        PlatformView.UpdateBackground(view.Background as Microsoft.Maui.Graphics.SolidPaint);
#elif WINDOWS
        if (PlatformView is MauiContentButton nativeView)
            nativeView.UpdateBackground(view.Background as Microsoft.Maui.Graphics.SolidPaint);
#endif
    }

    void UpdateChrome(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null)
            return;
#if ANDROID
        PlatformView.UpdateChrome(view.StrokeColor, view.StrokeThickness, view.CornerRadius);
#elif IOS || MACCATALYST
        PlatformView.UpdateChrome(view.StrokeColor, view.StrokeThickness, view.CornerRadius);
#elif WINDOWS
        if (PlatformView is MauiContentButton nativeView)
            nativeView.UpdateChrome(view.StrokeColor, view.StrokeThickness, view.CornerRadius);
#endif
    }

    void UpdateEnabled(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null)
            return;
#if ANDROID
        PlatformView.Enabled = view.IsEffectivelyEnabled;
#elif IOS || MACCATALYST
        PlatformView.Enabled = view.IsEffectivelyEnabled;
#elif WINDOWS
        PlatformView.IsEnabled = view.IsEffectivelyEnabled;
#endif
        if (!view.IsEffectivelyEnabled)
        {
#if ANDROID || IOS || MACCATALYST || WINDOWS
            CancelPlatformPress();
#endif
            view.SetPressed(false);
        }
    }

    void UpdatePressed(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null)
            return;
#if ANDROID
        PlatformView.Pressed = view.IsPressed;
#elif IOS || MACCATALYST
        PlatformView.Highlighted = view.IsPressed;
#endif
    }

    void UpdateSemantics(IContentButton view)
    {
        if (!ReferenceEquals(VirtualView, view) || PlatformView is null)
            return;
#if ANDROID
        PlatformView.ContentDescription = view.Semantics?.Description;
#elif IOS || MACCATALYST
        PlatformView.AccessibilityLabel = view.Semantics?.Description;
#elif WINDOWS
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(PlatformView, view.Semantics?.Description);
#endif
    }
}
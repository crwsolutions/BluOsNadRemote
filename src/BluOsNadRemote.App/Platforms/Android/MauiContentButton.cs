using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Views;
using Android.Widget;
using BluOsNadRemote.App.Controls;
using Google.Android.Material.Card;
using MauiColor = Microsoft.Maui.Graphics.Color;
using PlatformColor = Android.Graphics.Color;
using MauiRect = Microsoft.Maui.Graphics.Rect;
using MauiSize = Microsoft.Maui.Graphics.Size;
using MauiSolidColorPaint = Microsoft.Maui.Graphics.SolidPaint;

namespace BluOsNadRemote.App.Platforms.Android;

public sealed class ContentButtonKeyEventArgs(Keycode keyCode) : EventArgs
{
    public Keycode KeyCode { get; } = keyCode;
    public bool Handled { get; set; }
}

public class MauiContentButton : MaterialCardView
{
    readonly FrameLayout _contentHost;
    readonly int _defaultBackground;
    readonly ColorStateList? _defaultStrokeColor;
    readonly float _defaultRadius;

    public IContentButton? CrossPlatformLayout { get; set; }
    public event EventHandler? DetachedFromWindow;
    public event EventHandler<ContentButtonKeyEventArgs>? ActivationKeyDown;
    public event EventHandler<ContentButtonKeyEventArgs>? ActivationKeyUp;

    public MauiContentButton(Context? context) : base(context)
    {
        Clickable = true;
        Focusable = true;
        SoundEffectsEnabled = false;
        ImportantForAccessibility = ImportantForAccessibility.Yes;
        ClipToOutline = true;
        CardElevation = 0;
        UseCompatPadding = false;

        _defaultBackground = CardBackgroundColor?.DefaultColor ?? 0;
        _defaultStrokeColor = StrokeColorStateList;
        _defaultRadius = Radius;

        _contentHost = new FrameLayout(context!)
        {
            ImportantForAccessibility = ImportantForAccessibility.NoHideDescendants,
            LayoutParameters = new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent)
        };
        AddView(_contentHost);
    }

    public override bool OnInterceptTouchEvent(MotionEvent? ev) => true;

    public void SetContent(global::Android.Views.View? content)
    {
        _contentHost.RemoveAllViews();
        if (content is null)
            return;

        if (content.Parent is ViewGroup oldParent)
            oldParent.RemoveView(content);
        _contentHost.AddView(content, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
    }

    public void UpdateBackground(MauiSolidColorPaint? paint) =>
        SetCardBackgroundColor(paint is null ? _defaultBackground : ToPlatformColor(paint.Color).ToArgb());

    public void UpdateChrome(MauiColor? color, double width, int cornerRadius)
    {
        SetStrokeColor(color is null ? _defaultStrokeColor : ColorStateList.ValueOf(ToPlatformColor(color)));
        // The Material 3 card style gives MaterialCardView a default outline stroke; the button
        // has no border unless the app asks for one, so an unset width means zero, not the theme default.
        StrokeWidth = width < 0 ? 0 : (int)Math.Round(width * Density);
        Radius = cornerRadius < 0 ? _defaultRadius : cornerRadius * Density;
    }

    protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
    {
        var density = Density;
        var width = ToConstraint(widthMeasureSpec, density);
        var height = ToConstraint(heightMeasureSpec, density);
        var desired = CrossPlatformLayout?.CrossPlatformMeasure(width, height) ?? MauiSize.Zero;
        var measuredWidth = ResolvePixels(desired.Width * density, widthMeasureSpec);
        var measuredHeight = ResolvePixels(desired.Height * density, heightMeasureSpec);

        base.OnMeasure(
            MeasureSpec.MakeMeasureSpec(measuredWidth, MeasureSpecMode.Exactly),
            MeasureSpec.MakeMeasureSpec(measuredHeight, MeasureSpecMode.Exactly));
        SetMeasuredDimension(measuredWidth, measuredHeight);
    }

    protected override void OnLayout(bool changed, int l, int t, int r, int b)
    {
        base.OnLayout(changed, l, t, r, b);
        CrossPlatformLayout?.CrossPlatformArrange(new MauiRect(0, 0,
            (r - l) / Density, (b - t) / Density));
    }

    public override void OnInitializeAccessibilityNodeInfo(global::Android.Views.Accessibility.AccessibilityNodeInfo? info)
    {
        base.OnInitializeAccessibilityNodeInfo(info);
        if (info is not null)
            info.ClassName = "android.widget.Button";
    }

    protected override void OnDetachedFromWindow()
    {
        base.OnDetachedFromWindow();
        DetachedFromWindow?.Invoke(this, EventArgs.Empty);
    }

    public override bool OnKeyDown(Keycode keyCode, KeyEvent? e)
    {
        if (IsActivationKey(keyCode))
        {
            var args = new ContentButtonKeyEventArgs(keyCode);
            ActivationKeyDown?.Invoke(this, args);
            if (args.Handled)
                return true;
        }
        return base.OnKeyDown(keyCode, e);
    }

    public override bool OnKeyUp(Keycode keyCode, KeyEvent? e)
    {
        if (IsActivationKey(keyCode))
        {
            var args = new ContentButtonKeyEventArgs(keyCode);
            ActivationKeyUp?.Invoke(this, args);
            if (args.Handled)
                return true;
        }
        return base.OnKeyUp(keyCode, e);
    }

    public static bool IsActivationKey(Keycode keyCode) =>
        keyCode is Keycode.Enter or Keycode.DpadCenter or Keycode.Space;

    float Density => Resources?.DisplayMetrics?.Density ?? 1f;

    static double ToConstraint(int measureSpec, float density) =>
        MeasureSpec.GetMode(measureSpec) == MeasureSpecMode.Unspecified
            ? double.PositiveInfinity
            : MeasureSpec.GetSize(measureSpec) / density;

    static int ResolvePixels(double desired, int measureSpec)
    {
        var size = MeasureSpec.GetSize(measureSpec);
        return MeasureSpec.GetMode(measureSpec) switch
        {
            MeasureSpecMode.Exactly => size,
            MeasureSpecMode.AtMost => Math.Min(size, (int)Math.Ceiling(desired)),
            _ => (int)Math.Ceiling(desired)
        };
    }

    static PlatformColor ToPlatformColor(MauiColor color) => new(
        (int)Math.Round(color.Red * 255), (int)Math.Round(color.Green * 255),
        (int)Math.Round(color.Blue * 255), (int)Math.Round(color.Alpha * 255));
}
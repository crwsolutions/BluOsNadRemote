#if WINDOWS
using BluOsNadRemote.App.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinColor = Windows.UI.Color;
using MauiColor = Microsoft.Maui.Graphics.Color;
using MauiSolidColorPaint = Microsoft.Maui.Graphics.SolidPaint;

namespace BluOsNadRemote.App.Platforms.Windows;

public class MauiContentButton : Microsoft.Maui.Platform.MauiButton
{
    readonly Microsoft.Maui.Platform.ContentPanel _contentPanel = new();
    UIElement? _presentedContent;
    readonly object _defaultBackground;
    readonly object _defaultBorderBrush;
    readonly object _defaultBorderThickness;
    readonly object _defaultCornerRadius;

    public IContentButton? CrossPlatformLayout
    {
        get => _contentPanel.CrossPlatformLayout as IContentButton;
        set
        {
            _contentPanel.CrossPlatformLayout = value;
            _contentPanel.InvalidateMeasure();
            InvalidateMeasure();
        }
    }

    public MauiContentButton()
    {
        _defaultBackground = ReadLocalValue(BackgroundProperty);
        _defaultBorderBrush = ReadLocalValue(BorderBrushProperty);
        _defaultBorderThickness = ReadLocalValue(BorderThicknessProperty);
        _defaultCornerRadius = ReadLocalValue(CornerRadiusProperty);
        _contentPanel.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
        _contentPanel.VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch;
        _contentPanel.IsHitTestVisible = false;
        _contentPanel.Margin = new Microsoft.UI.Xaml.Thickness(0);
        Content = _contentPanel;
        Padding = new Microsoft.UI.Xaml.Thickness(0);
        HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
        VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetAccessibilityView(_contentPanel,
            Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }

    public void SetContent(UIElement? content)
    {
        if (ReferenceEquals(_presentedContent, content))
            return;

        if (_presentedContent is not null)
            _contentPanel.Children.Remove(_presentedContent);

        _presentedContent = null;
        if (content is null)
            return;

        if (content is FrameworkElement element && element.Parent is Panel oldPanel)
            oldPanel.Children.Remove(content);

        _contentPanel.Children.Add(content);
        _presentedContent = content;
    }

    public void UpdateBackground(MauiSolidColorPaint? paint)
    {
        if (paint is null)
            RestoreLocalValue(BackgroundProperty, _defaultBackground);
        else
            Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(ToWinColor(paint.Color));
    }

    public void UpdateChrome(MauiColor? color, double width, int cornerRadius)
    {
        if (color is null)
            RestoreLocalValue(BorderBrushProperty, _defaultBorderBrush);
        else
            BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(ToWinColor(color));

        if (width < 0)
            RestoreLocalValue(BorderThicknessProperty, _defaultBorderThickness);
        else
            BorderThickness = new Microsoft.UI.Xaml.Thickness(Math.Max(0, width));

        if (cornerRadius < 0)
            RestoreLocalValue(CornerRadiusProperty, _defaultCornerRadius);
        else
            CornerRadius = new Microsoft.UI.Xaml.CornerRadius(Math.Max(0, cornerRadius));
    }

    void RestoreLocalValue(DependencyProperty property, object value)
    {
        if (ReferenceEquals(value, DependencyProperty.UnsetValue))
            ClearValue(property);
        else
            SetValue(property, value);
    }

    static WinColor ToWinColor(MauiColor color) => WinColor.FromArgb(
        (byte)Math.Round(color.Alpha * 255), (byte)Math.Round(color.Red * 255),
        (byte)Math.Round(color.Green * 255), (byte)Math.Round(color.Blue * 255));
}
#endif
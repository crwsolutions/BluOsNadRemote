using System.ComponentModel;
using System.Windows.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace BluOsNadRemote.App.Controls;

[ContentProperty(nameof(Content))]
public class ContentButton : ContentView, IContentButton
{
    EventHandler? _canExecuteChangedHandler;

    public ContentButton() => PropertyChanged += OnContentButtonPropertyChanged;

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(ContentButton), propertyChanged: OnCommandChanged);

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(ContentButton), propertyChanged: OnCommandParameterChanged);

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public static readonly BindableProperty BorderColorProperty =
        BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(ContentButton));

    public Color? BorderColor
    {
        get => (Color?)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    public static readonly BindableProperty BorderWidthProperty =
        BindableProperty.Create(nameof(BorderWidth), typeof(double), typeof(ContentButton), -1d);

    public double BorderWidth
    {
        get => (double)GetValue(BorderWidthProperty);
        set => SetValue(BorderWidthProperty, value);
    }

    public static readonly BindableProperty CornerRadiusProperty =
        BindableProperty.Create(nameof(CornerRadius), typeof(int), typeof(ContentButton), -1);

    public int CornerRadius
    {
        get => (int)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    static readonly BindablePropertyKey IsPressedPropertyKey =
        BindableProperty.CreateReadOnly(nameof(IsPressed), typeof(bool), typeof(ContentButton), false);

    public static readonly BindableProperty IsPressedProperty = IsPressedPropertyKey.BindableProperty;
    public bool IsPressed => (bool)GetValue(IsPressedProperty);
    public bool IsCommandEnabled { get; private set; } = true;
    public bool IsEffectivelyEnabled => IsEnabled && IsCommandEnabled;
    public double StrokeThickness => BorderWidth;
    Color IButtonStroke.StrokeColor => BorderColor!;

    public event EventHandler? Clicked;
    public event EventHandler? Pressed;
    public event EventHandler? Released;

    IView? IContentButton.Content => Content;

    Size ICrossPlatformLayout.CrossPlatformMeasure(double widthConstraint, double heightConstraint) =>
        ContentButtonLayout.Measure(this, widthConstraint, heightConstraint);

    Size ICrossPlatformLayout.CrossPlatformArrange(Rect bounds)
    {
        ContentButtonLayout.Arrange(this, bounds);
        return bounds.Size;
    }

    Size IContentView.CrossPlatformMeasure(double widthConstraint, double heightConstraint) =>
        ((ICrossPlatformLayout)this).CrossPlatformMeasure(widthConstraint, heightConstraint);

    Size IContentView.CrossPlatformArrange(Rect bounds) =>
        ((ICrossPlatformLayout)this).CrossPlatformArrange(bounds);

    void IButton.Pressed() => SetPressed(true);
    void IButton.Released() => SetPressed(false);
    void IButton.Clicked() => Activate();
    void IContentButton.SetPressed(bool pressed) => SetPressed(pressed);
    void IContentButton.Activate() => Activate();

    internal void SetPressed(bool pressed)
    {
        pressed &= IsEffectivelyEnabled;
        if (IsPressed == pressed)
            return;

        SetValue(IsPressedPropertyKey, pressed);
        if (pressed)
            Pressed?.Invoke(this, EventArgs.Empty);
        else
            Released?.Invoke(this, EventArgs.Empty);
    }

    internal void Activate()
    {
        if (!IsEffectivelyEnabled || Command?.CanExecute(CommandParameter) == false)
        {
            UpdateCommandState();
            return;
        }

        Command?.Execute(CommandParameter);
        Clicked?.Invoke(this, EventArgs.Empty);
    }

    static void OnCommandChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var button = (ContentButton)bindable;
        button.SubscribeCommand(oldValue as ICommand, newValue as ICommand);
        button.UpdateCommandState();
    }

    static void OnCommandParameterChanged(BindableObject bindable, object? oldValue, object? newValue) =>
        ((ContentButton)bindable).UpdateCommandState();

    void SubscribeCommand(ICommand? oldCommand, ICommand? newCommand)
    {
        if (oldCommand is not null && _canExecuteChangedHandler is not null)
            oldCommand.CanExecuteChanged -= _canExecuteChangedHandler;

        var weakTarget = new WeakReference<ContentButton>(this);
        EventHandler? handler = null;
        handler = (sender, _) =>
        {
            if (weakTarget.TryGetTarget(out var target))
                target.UpdateCommandState();
            else if (sender is ICommand command && handler is not null)
                command.CanExecuteChanged -= handler;
        };
        _canExecuteChangedHandler = handler;

        if (newCommand is not null)
            newCommand.CanExecuteChanged += handler;
    }

    void UpdateCommandState()
    {
        if (Dispatcher.IsDispatchRequired)
        {
            Dispatcher.Dispatch(UpdateCommandState);
            return;
        }

        var canExecute = Command?.CanExecute(CommandParameter) ?? true;
        if (IsCommandEnabled != canExecute)
        {
            IsCommandEnabled = canExecute;
            OnPropertyChanged(nameof(IsCommandEnabled));
            Handler?.UpdateValue(nameof(IContentButton.IsCommandEnabled));
        }

        if (!IsEffectivelyEnabled)
            SetPressed(false);
    }

    void OnContentButtonPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(Content):
                InvalidateMeasure();
                Handler?.UpdateValue(nameof(IContentButton.Content));
                break;
            case nameof(Padding):
            case nameof(BorderWidth):
            case nameof(Width):
            case nameof(Height):
            case nameof(MinimumWidthRequest):
            case nameof(MaximumWidthRequest):
            case nameof(MinimumHeightRequest):
            case nameof(MaximumHeightRequest):
            case nameof(FlowDirection):
                InvalidateMeasure();
                if (e.PropertyName == nameof(BorderWidth))
                    Handler?.UpdateValue(nameof(IContentButton.StrokeThickness));
                break;
            case nameof(IsEnabled):
                if (!IsEnabled)
                    SetPressed(false);
                Handler?.UpdateValue(nameof(IContentButton.IsEnabled));
                break;
            case nameof(BorderColor):
                Handler?.UpdateValue(nameof(IButtonStroke.StrokeColor));
                break;
            case nameof(CornerRadius):
                Handler?.UpdateValue(nameof(IContentButton.CornerRadius));
                break;
        }
    }
}
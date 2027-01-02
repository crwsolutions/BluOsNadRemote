using BluOsNadRemote.App.Repositories;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Platform;

namespace BluOsNadRemote.App.Services;

public sealed partial class ThemeService
{
    public const string DARK = "dark";

    public const string LIGHT = "light";

    [Dependency]
    private readonly ThemeOverrideRepository _themeRepository;

    public void Initialize()
    {
        Application.Current!.UserAppTheme = _themeRepository.GetThemeOverride() switch
        {
            DARK => AppTheme.Dark,
            LIGHT => AppTheme.Light,
            _ => AppInfo.Current.RequestedTheme,
        };
    }

    public string? GetThemeOverride() => _themeRepository.GetThemeOverride();

    public void SetTheme(string value)
    {
        switch (value)
        {
            case DARK:
                _themeRepository.SetThemeOverride(DARK);
                break;
            case LIGHT:
                _themeRepository.SetThemeOverride(LIGHT);
                break;
            default:
                _themeRepository.ClearThemeOverride();
                break;
        }

        SetAppTheme(value switch
        {
            DARK => AppTheme.Dark,
            LIGHT => AppTheme.Light,
            _ => AppInfo.Current.RequestedTheme,
        });
    }

    private void SetAppTheme(AppTheme theme)
    {
        Application.Current!.UserAppTheme = theme;
        SetStatusBar();
    }

    /// <summary>
    /// Applies the status bar color and icon appearance, aligned with the navigation
    /// bar (top bar background). On Android the window's default status bar color
    /// (from colorPrimaryDark) is fixed at app start; this re-applies it after theme
    /// switches.
    /// </summary>
    public void SetStatusBar()
    {
#if IOS15_0_OR_GREATER || ANDROID
#pragma warning disable CA1416
        var dark = Application.Current!.UserAppTheme == AppTheme.Dark;
        StatusBar.SetColor((Color)Application.Current.Resources[dark ? "DarkTopBar" : "LightTopBar"]);
        StatusBar.SetStyle(dark ? StatusBarStyle.LightContent : StatusBarStyle.DarkContent);
#pragma warning restore CA1416
#endif
    }
}

using BluOsNadRemote.App.Controls;
using BluOsNadRemote.App.Handlers;
using BluOsNadRemote.App.Repositories;
using BluOsNadRemote.App.Services;
using CommunityToolkit.Maui;
using Microsoft.Maui.Handlers;

namespace BluOsNadRemote.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() =>
        MauiApp
            .CreateBuilder()
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit(options =>
            {
                options.SetShouldEnableSnackbarOnWindows(true);
            })
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<IContentButton, ContentButtonHandler>();
                handlers.AddHandler<ContentButton, ContentButtonHandler>();
                // UseMaterial3 resolves Slider to the Material slider (SliderHandler2), whose thick
                // M3 track and thumb do not fit the player UI; an exact registration wins over that
                // default, so keep the classic slider handler.
                handlers.AddHandler<Slider, SliderHandler>();
            })
            .ConfigurePreferences()
            .ConfigureRepositories()
            .ConfigureServices()
            .ConfigurePages()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("CrwMedia.ttf", "CrwMedia");
            })
            .Build();
}

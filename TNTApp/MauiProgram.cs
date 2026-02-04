using Microsoft.Extensions.Logging;
using TNTApp.Services;
using TNTApp.ViewModels;
using TNTApp.Views;
using CommunityToolkit.Maui;

namespace TNTApp;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        // Services
        builder.Services.AddSingleton<ITriviaService, TriviaService>();
        // ViewModels
        builder.Services.AddTransient<SetupViewModel>();
        builder.Services.AddTransient<QuizViewModel>();
        builder.Services.AddTransient<ResultsViewModel>();
        // Pages
        builder.Services.AddTransient<SetupPage>();
        builder.Services.AddTransient<QuizPage>();
        builder.Services.AddTransient<ResultsPage>();
        // Shell
        builder.Services.AddSingleton<AppShell>();
        return builder.Build();
    }
}
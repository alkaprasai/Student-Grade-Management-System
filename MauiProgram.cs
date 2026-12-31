using Microsoft.Maui.Storage;
using StudentGradeManager.Services;

namespace StudentGradeManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();

        builder.Services.AddSingleton(
            _ => new GradeStore(
                Path.Combine(
                    FileSystem.Current.AppDataDirectory,
                    "gradebook.db"
                )
            )
        );

        return builder.Build();
    }
}
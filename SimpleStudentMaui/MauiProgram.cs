using Microsoft.Extensions.Logging;
using Microsoft.Maui.Devices;
using SimpleStudent.Core.Auth;
using SimpleStudent.Core.Configuration;
using SimpleStudent.Core.Services;
using SimpleStudent.ViewModels;
using SimpleStudentMaui.Services;

namespace SimpleStudentMaui;

/// <summary>
/// Composition root of the MAUI app. Here we use the built-in dependency injection container:
/// we register WHAT implements an interface, the container creates the objects and passes them to constructors
/// (MainPage needs MainViewModel, MainViewModel needs ApiConnection, IStudentService, IDialogService).
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Dev = the .NET API in Docker on the computer. The Android emulator reaches that computer as 10.0.2.2.
        var isAndroid = DeviceInfo.Platform == DevicePlatform.Android;
        var devBaseUrl = isAndroid ? "http://10.0.2.2:6001" : ApiConnection.DefaultDevBaseUrl;
        var tokenUrl = isAndroid ? "http://10.0.2.2:6050/connect/token" : ClientCredentials.DefaultDevTokenUrl;
        var credentials = new ClientCredentials(tokenUrl, "simplestudent-maui", "maui-dev-secret");

        builder.Services.AddSingleton(new ApiConnection(devBaseUrl, credentials));
        builder.Services.AddSingleton<IStudentService, StudentService>();
        builder.Services.AddSingleton<IDialogService, MauiDialogService>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

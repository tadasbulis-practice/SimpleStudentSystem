using Microsoft.Extensions.DependencyInjection;

namespace SimpleStudentMaui;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    /// <summary>
    /// MainPage is NOT taken as a constructor parameter on purpose: the DI container would create it
    /// before InitializeComponent() has loaded App.xaml, and MainPage.xaml uses resources defined there
    /// ({StaticResource Panel}, {StaticResource Muted} ...) – the app would crash at start.
    /// So we take the service provider and ask for MainPage when the window is created.
    /// </summary>
    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new NavigationPage(_services.GetRequiredService<MainPage>())) { Title = "SimpleStudent" };
}

namespace SimpleStudentMaui;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    /// <summary>MainPage comes from the DI container (see MauiProgram), together with its view model.</summary>
    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new NavigationPage(_mainPage)) { Title = "SimpleStudent" };
}

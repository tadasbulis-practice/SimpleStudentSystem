using SimpleStudent.ViewModels;

namespace SimpleStudentMaui;

/// <summary>
/// No logic here: the page binds to MainViewModel (the same class the WPF window uses).
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.Students.Count == 0 && !_viewModel.IsBusy)
            _viewModel.LoadCommand.Execute(null);
    }
}

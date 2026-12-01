using System.Windows;
using SimpleStudent.Core.Configuration;
using SimpleStudent.Core.Services;
using SimpleStudent.ViewModels;
using SimpleStudentWpf.Services;

namespace SimpleStudentWpf;

/// <summary>
/// Composition root: the one place where the objects are created and connected.
/// Every class gets what it needs through its constructor – no class creates its own dependencies.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var connection = new ApiConnection();                 // Dev: http://localhost:6001 (.NET API in Docker)
        IStudentService students = new StudentService(connection);
        IDialogService dialogs = new WpfDialogService();
        var viewModel = new MainViewModel(connection, students, dialogs);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();

        viewModel.LoadCommand.Execute(null);
    }
}

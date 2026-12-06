using System.Windows;
using SimpleStudent.Core.Auth;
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

        // Dev: http://localhost:6001 (.NET API in Docker); token from SimpleStudentAuth on http://localhost:6050
        var credentials = new ClientCredentials(ClientCredentials.DefaultDevTokenUrl, "simplestudent-wpf", "wpf-dev-secret");
        var connection = new ApiConnection(ApiConnection.DefaultDevBaseUrl, credentials);
        IStudentService students = new StudentService(connection);
        IDialogService dialogs = new WpfDialogService();
        var viewModel = new MainViewModel(connection, students, dialogs);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();

        viewModel.LoadCommand.Execute(null);
    }
}

using SimpleStudent.Core.Auth;
using SimpleStudent.Core.Configuration;
using SimpleStudent.Core.Services;

namespace SimpleStudentWinForms;

internal static class Program
{
    /// <summary>
    /// Composition root: the objects are created here and passed to the form through its constructor.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();   // high DPI, visual styles, default font

        // Dev: http://localhost:6001 (.NET API in Docker); token from SimpleStudentAuth on http://localhost:6050
        var credentials = new ClientCredentials(ClientCredentials.DefaultDevTokenUrl, "simplestudent-winforms", "winforms-dev-secret");
        var connection = new ApiConnection(ApiConnection.DefaultDevBaseUrl, credentials);
        IStudentService students = new StudentService(connection);

        Application.Run(new MainForm(connection, students));
    }
}

using SimpleStudent.ViewModels;

namespace SimpleStudentMaui.Services;

/// <summary><see cref="IDialogService"/> for .NET MAUI – native alert dialogs on every platform.</summary>
public sealed class MauiDialogService : IDialogService
{
    private static Page CurrentPage =>
        Application.Current?.Windows.FirstOrDefault()?.Page
        ?? throw new InvalidOperationException("The app has no window yet.");

    public Task ShowErrorAsync(string title, string message) =>
        CurrentPage.DisplayAlertAsync(title, message, "OK");

    public Task<bool> ConfirmAsync(string title, string message) =>
        CurrentPage.DisplayAlertAsync(title, message, "Yes", "No");
}

using System.Windows;
using SimpleStudent.ViewModels;

namespace SimpleStudentWpf.Services;

/// <summary><see cref="IDialogService"/> for WPF – standard message boxes.</summary>
public sealed class WpfDialogService : IDialogService
{
    public Task ShowErrorAsync(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        return Task.CompletedTask;
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        var answer = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return Task.FromResult(answer == MessageBoxResult.Yes);
    }
}

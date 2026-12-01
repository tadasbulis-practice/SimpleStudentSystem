namespace SimpleStudent.ViewModels;

/// <summary>
/// Messages and questions to the user. The view model must not know WPF's MessageBox or MAUI's DisplayAlert,
/// so it talks to this interface and each app gives its own implementation (polymorphism + dependency injection):
///   WPF:  SimpleStudentWpf/Services/WpfDialogService.cs
///   MAUI: SimpleStudentMaui/Services/MauiDialogService.cs
/// </summary>
public interface IDialogService
{
    Task ShowErrorAsync(string title, string message);

    /// <returns>true when the user answered Yes.</returns>
    Task<bool> ConfirmAsync(string title, string message);
}

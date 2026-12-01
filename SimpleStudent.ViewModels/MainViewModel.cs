using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Configuration;
using SimpleStudent.Core.Services;

namespace SimpleStudent.ViewModels;

/// <summary>
/// Everything the main window (WPF) or main page (MAUI) shows and does:
/// environment selector, API info, student list, new / edit / delete.
///
/// The dependencies come in through the constructor (dependency injection) – as interfaces where it matters,
/// so the same class works in WPF, in MAUI and in a unit test with fake services.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly ApiConnection _connection;
    private readonly IStudentService _students;
    private readonly IDialogService _dialogs;
    private readonly bool _ready;

    public MainViewModel(ApiConnection connection, IStudentService students, IDialogService dialogs)
    {
        _connection = connection;
        _students = students;
        _dialogs = dialogs;

        Environments = new ObservableCollection<EnvironmentOption>(EnvironmentOption.All(connection.DevBaseUrl));
        SelectedEnvironment = Environments.First(e => e.Environment == connection.Environment);
        CustomUrl = connection.CustomBaseUrl;
        _ready = true;   // from now on a new selection switches the API
    }

    public ObservableCollection<EnvironmentOption> Environments { get; }

    public ObservableCollection<Student> Students { get; } = [];

    public StudentEditorViewModel Editor { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCustom))]
    private EnvironmentOption _selectedEnvironment = null!;

    /// <summary>Address typed for "Custom address"; applied with <see cref="ApplyCustomUrlCommand"/>.</summary>
    [ObservableProperty] private string _customUrl = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private Student? _selectedStudent;

    [ObservableProperty] private bool _isBusy;

    /// <summary>true while the editor is shown instead of / next to the list.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsListVisible))]
    private bool _isEditing;

    [ObservableProperty] private string _status = "";

    [ObservableProperty] private string _apiInfo = "";

    public bool IsCustom => SelectedEnvironment.Environment == ApiEnvironment.Custom;

    public bool IsListVisible => !IsEditing;

    /// <summary>Production: the list works, changing does not (the API answers 403).</summary>
    public bool CanChange => !_connection.IsReadOnly;

    public string BaseUrl => _connection.BaseUrl;

    partial void OnSelectedEnvironmentChanged(EnvironmentOption value)
    {
        if (!_ready || value.Environment == ApiEnvironment.Custom) return;   // Custom waits for "Apply"
        SwitchTo(value.Environment, null);
    }

    [RelayCommand]
    private void ApplyCustomUrl()
    {
        var error = ApiConnection.ValidateAddress(CustomUrl);
        if (error is not null)
        {
            Status = error;
            return;
        }
        SwitchTo(ApiEnvironment.Custom, CustomUrl);
    }

    private void SwitchTo(ApiEnvironment environment, string? customUrl)
    {
        _connection.Select(environment, customUrl);
        IsEditing = false;
        OnPropertyChanged(nameof(BaseUrl));
        OnPropertyChanged(nameof(CanChange));
        NewCommand.NotifyCanExecuteChanged();
        EditCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        LoadCommand.Execute(null);
    }

    /// <summary>GET /api/info and GET /api/students.</summary>
    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Status = $"Loading from {BaseUrl} …";
        try
        {
            var info = await _students.GetInfoAsync();
            ApiInfo = $"{info.Service} {info.Version} · {info.Environment}";

            var list = await _students.GetAllAsync();
            Students.Clear();
            foreach (var student in list) Students.Add(student);
            Status = $"{Students.Count} students · {BaseUrl}" + (CanChange ? "" : " · read-only");
        }
        catch (Exception ex)
        {
            Students.Clear();
            ApiInfo = "";
            Status = ApiErrors.ToMessage(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanChange))]
    private void New()
    {
        Editor.Load(null);
        IsEditing = true;
    }

    [RelayCommand(CanExecute = nameof(CanEditSelected))]
    private void Edit()
    {
        Editor.Load(SelectedStudent!.Clone());
        IsEditing = true;
    }

    [RelayCommand(CanExecute = nameof(CanEditSelected))]
    private async Task DeleteAsync()
    {
        var student = SelectedStudent!;
        if (!await _dialogs.ConfirmAsync("Delete student", $"Delete {student}?")) return;

        try
        {
            await _students.DeleteAsync(student.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("Delete failed", ApiErrors.ToMessage(ex));
        }
    }

    private bool CanEditSelected() => SelectedStudent is not null && CanChange;

    /// <summary>Validates the form, then POST (new) or PUT (existing).</summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!Editor.Validate()) return;

        try
        {
            IsBusy = true;
            var saved = await _students.SaveAsync(Editor.ToStudent());
            IsEditing = false;
            await LoadAsync();
            SelectedStudent = Students.FirstOrDefault(s => s.Id == saved.Id);
        }
        catch (Exception ex)
        {
            Editor.ErrorText = ApiErrors.ToMessage(ex);   // e.g. 400 validation errors from the API
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel() => IsEditing = false;
}

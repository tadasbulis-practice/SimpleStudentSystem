using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Validation;

namespace SimpleStudent.ViewModels;

/// <summary>
/// The "new / edit student" form. Text boxes bind to these properties; the year is text so that
/// a half-typed value ("20") does not break the binding – it is checked in <see cref="Validate"/>.
/// </summary>
public partial class StudentEditorViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    [NotifyPropertyChangedFor(nameof(IsNew))]
    private int _id;

    [ObservableProperty] private string _firstName = "";
    [ObservableProperty] private string _lastName = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _studyProgram = "";
    [ObservableProperty] private string _enrollmentYear = "";

    /// <summary>All problems in one text (shown under the form); empty when there are none.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasErrors))]
    private string _errorText = "";

    public bool IsNew => Id == 0;

    public string Title => IsNew ? "New student" : $"Edit student #{Id}";

    public bool HasErrors => ErrorText.Length > 0;

    /// <summary>Fills the form from a student, or empties it for a new one (null).</summary>
    public void Load(Student? student)
    {
        Id = student?.Id ?? 0;
        FirstName = student?.FirstName ?? "";
        LastName = student?.LastName ?? "";
        Email = student?.Email ?? "";
        StudyProgram = student?.StudyProgram ?? "";
        EnrollmentYear = student is null
            ? DateTime.Today.Year.ToString(CultureInfo.InvariantCulture)
            : student.EnrollmentYear.ToString(CultureInfo.InvariantCulture);
        ErrorText = "";
    }

    /// <summary>The form as a <see cref="Student"/> (year 0 when it is not a number – the validator reports it).</summary>
    public Student ToStudent() => new()
    {
        Id = Id,
        FirstName = FirstName.Trim(),
        LastName = LastName.Trim(),
        Email = Email.Trim(),
        StudyProgram = StudyProgram.Trim(),
        EnrollmentYear = int.TryParse(EnrollmentYear, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) ? year : 0,
    };

    /// <summary>Runs <see cref="StudentValidator"/>; fills <see cref="ErrorText"/>. True when the form is valid.</summary>
    public bool Validate()
    {
        var errors = StudentValidator.Validate(ToStudent());
        ErrorText = string.Join(Environment.NewLine, errors.Values);
        return errors.Count == 0;
    }
}

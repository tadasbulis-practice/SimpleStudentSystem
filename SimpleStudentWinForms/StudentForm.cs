using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Services;
using SimpleStudent.Core.Validation;

namespace SimpleStudentWinForms;

/// <summary>
/// Modal dialog for a new or an existing student.
/// OK: validates (ErrorProvider shows a red icon next to wrong fields), saves through IStudentService,
/// and closes with DialogResult.OK only when the API accepted the data.
/// </summary>
public partial class StudentForm : Form
{
    private readonly Student _student;
    private readonly IStudentService _students;

    public StudentForm(Student student, IStudentService students)
    {
        _student = student;
        _students = students;

        InitializeComponent();

        Text = student.Id == 0 ? "New student" : $"Edit student #{student.Id}";
        txtFirstName.Text = student.FirstName;
        txtLastName.Text = student.LastName;
        txtEmail.Text = student.Email;
        txtStudyProgram.Text = student.StudyProgram;
        numYear.Value = Math.Clamp(student.EnrollmentYear, (int)numYear.Minimum, (int)numYear.Maximum);
    }

    /// <summary>The student as the API returned it after saving (with the new Id); null until saved.</summary>
    public Student? SavedStudent { get; private set; }

    private async void btnOk_Click(object? sender, EventArgs e)
    {
        // 1. Copy the form into the object
        _student.FirstName = txtFirstName.Text.Trim();
        _student.LastName = txtLastName.Text.Trim();
        _student.Email = txtEmail.Text.Trim();
        _student.StudyProgram = txtStudyProgram.Text.Trim();
        _student.EnrollmentYear = (int)numYear.Value;

        // 2. Validate – the same StudentValidator as WPF and MAUI
        if (!ShowErrors(StudentValidator.Validate(_student))) return;

        // 3. Save: POST (new) or PUT (existing)
        btnOk.Enabled = false;
        UseWaitCursor = true;
        try
        {
            SavedStudent = await _students.SaveAsync(_student);
            DialogResult = DialogResult.OK;   // closes the dialog
        }
        catch (Exception ex)
        {
            lblError.Text = ApiErrors.ToMessage(ex);
        }
        finally
        {
            btnOk.Enabled = true;
            UseWaitCursor = false;
        }
    }

    /// <summary>Shows each message next to its control; returns true when there are no errors.</summary>
    private bool ShowErrors(IReadOnlyDictionary<string, string> errors)
    {
        var controls = new Dictionary<string, Control>
        {
            [nameof(Student.FirstName)] = txtFirstName,
            [nameof(Student.LastName)] = txtLastName,
            [nameof(Student.Email)] = txtEmail,
            [nameof(Student.StudyProgram)] = txtStudyProgram,
            [nameof(Student.EnrollmentYear)] = numYear,
        };

        foreach (var (field, control) in controls)
            errorProvider.SetError(control, errors.TryGetValue(field, out var message) ? message : "");

        lblError.Text = errors.Count == 0 ? "" : "Please correct the marked fields.";
        return errors.Count == 0;
    }
}

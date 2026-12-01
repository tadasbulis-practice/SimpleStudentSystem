using System.ComponentModel;
using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Configuration;
using SimpleStudent.Core.Services;

namespace SimpleStudentWinForms;

/// <summary>
/// Main window: environment selector, student list, New / Edit / Delete.
/// Classic WinForms: the controls are created in MainForm.Designer.cs (form designer),
/// the behaviour is written in event handlers here (Click, SelectedIndexChanged ...).
/// </summary>
public partial class MainForm : Form
{
    private readonly ApiConnection _connection;
    private readonly IStudentService _students;

    /// <summary>The grid shows this list; BindingList tells the grid when items are added or removed.</summary>
    private readonly BindingList<Student> _list = [];

    private bool _loading;

    public MainForm(ApiConnection connection, IStudentService students)
    {
        _connection = connection;
        _students = students;

        InitializeComponent();

        gridStudents.AutoGenerateColumns = false;
        gridStudents.DataSource = _list;

        cmbEnvironment.DataSource = EnvironmentOption.All(connection.DevBaseUrl).ToList();
        txtCustomUrl.Text = connection.CustomBaseUrl;
        UpdateCustomControls();
    }

    // ── Loading ─────────────────────────────────────────────────────────────────

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadStudentsAsync();
    }

    /// <summary>GET /api/info + GET /api/students → grid.</summary>
    private async Task LoadStudentsAsync()
    {
        if (_loading) return;
        _loading = true;
        UseWaitCursor = true;
        lblStatus.Text = $"Loading from {_connection.BaseUrl} …";
        lblApi.Text = _connection.BaseUrl;

        try
        {
            var info = await _students.GetInfoAsync();
            lblApi.Text = $"{_connection.BaseUrl}  ·  {info.Service} {info.Version} · {info.Environment}";

            var students = await _students.GetAllAsync();
            _list.Clear();
            foreach (var student in students) _list.Add(student);

            lblStatus.Text = $"{_list.Count} students" + (_connection.IsReadOnly ? " · read-only environment" : "");
        }
        catch (Exception ex)
        {
            _list.Clear();
            lblStatus.Text = ApiErrors.ToMessage(ex);
        }
        finally
        {
            _loading = false;
            UseWaitCursor = false;
            UpdateButtons();
        }
    }

    // ── Environment ─────────────────────────────────────────────────────────────

    private async void cmbEnvironment_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        UpdateCustomControls();
        if (cmbEnvironment.SelectedItem is not EnvironmentOption option) return;
        if (option.Environment == ApiEnvironment.Custom) return;   // waits for "Apply"

        _connection.Select(option.Environment);
        await LoadStudentsAsync();
    }

    private async void btnApply_Click(object? sender, EventArgs e)
    {
        var error = ApiConnection.ValidateAddress(txtCustomUrl.Text);
        if (error is not null)
        {
            MessageBox.Show(this, error, "Custom address", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _connection.Select(ApiEnvironment.Custom, txtCustomUrl.Text);
        await LoadStudentsAsync();
    }

    private async void btnRefresh_Click(object? sender, EventArgs e) => await LoadStudentsAsync();

    private void UpdateCustomControls()
    {
        var isCustom = (cmbEnvironment.SelectedItem as EnvironmentOption)?.Environment == ApiEnvironment.Custom;
        txtCustomUrl.Visible = isCustom;
        btnApply.Visible = isCustom;
    }

    // ── New / Edit / Delete ─────────────────────────────────────────────────────

    private Student? SelectedStudent => gridStudents.CurrentRow?.DataBoundItem as Student;

    private void gridStudents_SelectionChanged(object? sender, EventArgs e) => UpdateButtons();

    private void gridStudents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && btnEdit.Enabled) btnEdit.PerformClick();
    }

    private void UpdateButtons()
    {
        var canChange = !_connection.IsReadOnly;
        btnNew.Enabled = canChange;
        btnEdit.Enabled = canChange && SelectedStudent is not null;
        btnDelete.Enabled = canChange && SelectedStudent is not null;
    }

    private async void btnNew_Click(object? sender, EventArgs e) => await EditAsync(new Student
    {
        FirstName = "",
        LastName = "",
        Email = "",
        StudyProgram = "",
        EnrollmentYear = DateTime.Today.Year,
    });

    private async void btnEdit_Click(object? sender, EventArgs e)
    {
        if (SelectedStudent is { } student) await EditAsync(student.Clone());
    }

    /// <summary>Opens StudentForm as a modal dialog; on OK saves through the service and reloads.</summary>
    private async Task EditAsync(Student student)
    {
        using var form = new StudentForm(student, _students);
        if (form.ShowDialog(this) != DialogResult.OK) return;

        await LoadStudentsAsync();
        SelectRow(form.SavedStudent?.Id);
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedStudent is not { } student) return;

        var answer = MessageBox.Show(this, $"Delete {student}?", "Delete student",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            await _students.DeleteAsync(student.Id);
            await LoadStudentsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ApiErrors.ToMessage(ex), "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SelectRow(int? id)
    {
        if (id is null) return;
        foreach (DataGridViewRow row in gridStudents.Rows)
        {
            if (row.DataBoundItem is Student s && s.Id == id)
            {
                row.Selected = true;
                gridStudents.CurrentCell = row.Cells[0];
                return;
            }
        }
    }
}

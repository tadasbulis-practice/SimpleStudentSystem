#nullable disable   // controls are created in InitializeComponent, not in the constructor

namespace SimpleStudentWinForms;

partial class MainForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        panelTop = new Panel();
        lblApi = new Label();
        btnRefresh = new Button();
        btnApply = new Button();
        txtCustomUrl = new TextBox();
        cmbEnvironment = new ComboBox();
        lblEnvironment = new Label();
        panelButtons = new FlowLayoutPanel();
        btnNew = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        gridStudents = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colFirstName = new DataGridViewTextBoxColumn();
        colLastName = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colStudyProgram = new DataGridViewTextBoxColumn();
        colEnrollmentYear = new DataGridViewTextBoxColumn();
        panelTop.SuspendLayout();
        panelButtons.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridStudents).BeginInit();
        SuspendLayout();
        //
        // panelTop
        //
        panelTop.BackColor = Color.FromArgb(243, 244, 246);
        panelTop.Controls.Add(lblApi);
        panelTop.Controls.Add(btnRefresh);
        panelTop.Controls.Add(btnApply);
        panelTop.Controls.Add(txtCustomUrl);
        panelTop.Controls.Add(cmbEnvironment);
        panelTop.Controls.Add(lblEnvironment);
        panelTop.Dock = DockStyle.Top;
        panelTop.Location = new Point(0, 0);
        panelTop.Name = "panelTop";
        panelTop.Padding = new Padding(8);
        panelTop.Size = new Size(984, 72);
        panelTop.TabIndex = 0;
        //
        // lblEnvironment
        //
        lblEnvironment.AutoSize = true;
        lblEnvironment.Location = new Point(11, 15);
        lblEnvironment.Name = "lblEnvironment";
        lblEnvironment.Size = new Size(96, 15);
        lblEnvironment.TabIndex = 0;
        lblEnvironment.Text = "API environment:";
        //
        // cmbEnvironment
        //
        cmbEnvironment.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEnvironment.Location = new Point(120, 11);
        cmbEnvironment.Name = "cmbEnvironment";
        cmbEnvironment.Size = new Size(260, 23);
        cmbEnvironment.TabIndex = 1;
        cmbEnvironment.SelectionChangeCommitted += cmbEnvironment_SelectionChangeCommitted;
        //
        // txtCustomUrl
        //
        txtCustomUrl.Location = new Point(390, 11);
        txtCustomUrl.Name = "txtCustomUrl";
        txtCustomUrl.PlaceholderText = "http://192.168.1.20:6001";
        txtCustomUrl.Size = new Size(240, 23);
        txtCustomUrl.TabIndex = 2;
        //
        // btnApply
        //
        btnApply.Location = new Point(640, 10);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(80, 25);
        btnApply.TabIndex = 3;
        btnApply.Text = "Apply";
        btnApply.UseVisualStyleBackColor = true;
        btnApply.Click += btnApply_Click;
        //
        // btnRefresh
        //
        btnRefresh.Location = new Point(730, 10);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(80, 25);
        btnRefresh.TabIndex = 4;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        //
        // lblApi
        //
        lblApi.AutoSize = true;
        lblApi.ForeColor = Color.FromArgb(75, 85, 99);
        lblApi.Location = new Point(11, 45);
        lblApi.Name = "lblApi";
        lblApi.Size = new Size(0, 15);
        lblApi.TabIndex = 5;
        //
        // panelButtons
        //
        panelButtons.Controls.Add(btnNew);
        panelButtons.Controls.Add(btnEdit);
        panelButtons.Controls.Add(btnDelete);
        panelButtons.Dock = DockStyle.Bottom;
        panelButtons.Location = new Point(0, 497);
        panelButtons.Name = "panelButtons";
        panelButtons.Padding = new Padding(8, 6, 8, 6);
        panelButtons.Size = new Size(984, 42);
        panelButtons.TabIndex = 2;
        //
        // btnNew
        //
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(90, 27);
        btnNew.TabIndex = 0;
        btnNew.Text = "New";
        btnNew.UseVisualStyleBackColor = true;
        btnNew.Click += btnNew_Click;
        //
        // btnEdit
        //
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(90, 27);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        //
        // btnDelete
        //
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 27);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Location = new Point(0, 539);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 3;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 17);
        //
        // gridStudents
        //
        gridStudents.AllowUserToAddRows = false;
        gridStudents.AllowUserToDeleteRows = false;
        gridStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridStudents.BackgroundColor = SystemColors.Window;
        gridStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridStudents.Columns.AddRange(new DataGridViewColumn[] { colId, colFirstName, colLastName, colEmail, colStudyProgram, colEnrollmentYear });
        gridStudents.Dock = DockStyle.Fill;
        gridStudents.Location = new Point(0, 72);
        gridStudents.MultiSelect = false;
        gridStudents.Name = "gridStudents";
        gridStudents.ReadOnly = true;
        gridStudents.RowHeadersVisible = false;
        gridStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridStudents.Size = new Size(984, 425);
        gridStudents.TabIndex = 1;
        gridStudents.CellDoubleClick += gridStudents_CellDoubleClick;
        gridStudents.SelectionChanged += gridStudents_SelectionChanged;
        //
        // colId
        //
        colId.DataPropertyName = "Id";
        colId.FillWeight = 30F;
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.ReadOnly = true;
        //
        // colFirstName
        //
        colFirstName.DataPropertyName = "FirstName";
        colFirstName.HeaderText = "First name";
        colFirstName.Name = "colFirstName";
        colFirstName.ReadOnly = true;
        //
        // colLastName
        //
        colLastName.DataPropertyName = "LastName";
        colLastName.HeaderText = "Last name";
        colLastName.Name = "colLastName";
        colLastName.ReadOnly = true;
        //
        // colEmail
        //
        colEmail.DataPropertyName = "Email";
        colEmail.FillWeight = 140F;
        colEmail.HeaderText = "Email";
        colEmail.Name = "colEmail";
        colEmail.ReadOnly = true;
        //
        // colStudyProgram
        //
        colStudyProgram.DataPropertyName = "StudyProgram";
        colStudyProgram.FillWeight = 120F;
        colStudyProgram.HeaderText = "Study program";
        colStudyProgram.Name = "colStudyProgram";
        colStudyProgram.ReadOnly = true;
        //
        // colEnrollmentYear
        //
        colEnrollmentYear.DataPropertyName = "EnrollmentYear";
        colEnrollmentYear.FillWeight = 40F;
        colEnrollmentYear.HeaderText = "Year";
        colEnrollmentYear.Name = "colEnrollmentYear";
        colEnrollmentYear.ReadOnly = true;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.Add(gridStudents);
        Controls.Add(panelButtons);
        Controls.Add(statusStrip);
        Controls.Add(panelTop);
        MinimumSize = new Size(760, 420);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SimpleStudent – WinForms";
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        panelButtons.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridStudents).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel panelTop;
    private Label lblEnvironment;
    private ComboBox cmbEnvironment;
    private TextBox txtCustomUrl;
    private Button btnApply;
    private Button btnRefresh;
    private Label lblApi;
    private FlowLayoutPanel panelButtons;
    private Button btnNew;
    private Button btnEdit;
    private Button btnDelete;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private DataGridView gridStudents;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colFirstName;
    private DataGridViewTextBoxColumn colLastName;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colStudyProgram;
    private DataGridViewTextBoxColumn colEnrollmentYear;
}

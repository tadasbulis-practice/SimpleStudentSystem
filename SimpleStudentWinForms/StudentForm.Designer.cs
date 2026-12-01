#nullable disable   // controls are created in InitializeComponent, not in the constructor

namespace SimpleStudentWinForms;

partial class StudentForm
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
        components = new System.ComponentModel.Container();
        table = new TableLayoutPanel();
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblStudyProgram = new Label();
        txtStudyProgram = new TextBox();
        lblYear = new Label();
        numYear = new NumericUpDown();
        lblError = new Label();
        panelButtons = new FlowLayoutPanel();
        btnCancel = new Button();
        btnOk = new Button();
        errorProvider = new ErrorProvider(components);
        table.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
        panelButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // table
        //
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        table.Controls.Add(lblFirstName, 0, 0);
        table.Controls.Add(txtFirstName, 1, 0);
        table.Controls.Add(lblLastName, 0, 1);
        table.Controls.Add(txtLastName, 1, 1);
        table.Controls.Add(lblEmail, 0, 2);
        table.Controls.Add(txtEmail, 1, 2);
        table.Controls.Add(lblStudyProgram, 0, 3);
        table.Controls.Add(txtStudyProgram, 1, 3);
        table.Controls.Add(lblYear, 0, 4);
        table.Controls.Add(numYear, 1, 4);
        table.Controls.Add(lblError, 0, 5);
        table.Dock = DockStyle.Fill;
        table.Location = new Point(12, 12);
        table.Name = "table";
        table.RowCount = 6;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        table.Size = new Size(400, 205);
        table.TabIndex = 0;
        //
        // lblFirstName
        //
        lblFirstName.Anchor = AnchorStyles.Left;
        lblFirstName.AutoSize = true;
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Text = "First name";
        //
        // txtFirstName
        //
        txtFirstName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFirstName.MaxLength = 100;
        txtFirstName.Name = "txtFirstName";
        txtFirstName.TabIndex = 0;
        //
        // lblLastName
        //
        lblLastName.Anchor = AnchorStyles.Left;
        lblLastName.AutoSize = true;
        lblLastName.Name = "lblLastName";
        lblLastName.Text = "Last name";
        //
        // txtLastName
        //
        txtLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtLastName.MaxLength = 100;
        txtLastName.Name = "txtLastName";
        txtLastName.TabIndex = 1;
        //
        // lblEmail
        //
        lblEmail.Anchor = AnchorStyles.Left;
        lblEmail.AutoSize = true;
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Email";
        //
        // txtEmail
        //
        txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtEmail.MaxLength = 200;
        txtEmail.Name = "txtEmail";
        txtEmail.TabIndex = 2;
        //
        // lblStudyProgram
        //
        lblStudyProgram.Anchor = AnchorStyles.Left;
        lblStudyProgram.AutoSize = true;
        lblStudyProgram.Name = "lblStudyProgram";
        lblStudyProgram.Text = "Study program";
        //
        // txtStudyProgram
        //
        txtStudyProgram.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtStudyProgram.MaxLength = 100;
        txtStudyProgram.Name = "txtStudyProgram";
        txtStudyProgram.TabIndex = 3;
        //
        // lblYear
        //
        lblYear.Anchor = AnchorStyles.Left;
        lblYear.AutoSize = true;
        lblYear.Name = "lblYear";
        lblYear.Text = "Enrollment year";
        //
        // numYear
        //
        numYear.Anchor = AnchorStyles.Left;
        numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        numYear.Name = "numYear";
        numYear.Size = new Size(90, 23);
        numYear.TabIndex = 4;
        numYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        //
        // lblError
        //
        table.SetColumnSpan(lblError, 2);
        lblError.Dock = DockStyle.Fill;
        lblError.ForeColor = Color.Firebrick;
        lblError.Name = "lblError";
        lblError.Padding = new Padding(0, 8, 0, 0);
        //
        // panelButtons
        //
        panelButtons.Controls.Add(btnCancel);
        panelButtons.Controls.Add(btnOk);
        panelButtons.Dock = DockStyle.Bottom;
        panelButtons.FlowDirection = FlowDirection.RightToLeft;
        panelButtons.Location = new Point(12, 217);
        panelButtons.Name = "panelButtons";
        panelButtons.Size = new Size(400, 36);
        panelButtons.TabIndex = 1;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 27);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        //
        // btnOk
        //
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(90, 27);
        btnOk.TabIndex = 0;
        btnOk.Text = "Save";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += btnOk_Click;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // StudentForm
        //
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(424, 265);
        Controls.Add(table);
        Controls.Add(panelButtons);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "StudentForm";
        Padding = new Padding(12);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student";
        table.ResumeLayout(false);
        table.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
        panelButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel table;
    private Label lblFirstName;
    private TextBox txtFirstName;
    private Label lblLastName;
    private TextBox txtLastName;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblStudyProgram;
    private TextBox txtStudyProgram;
    private Label lblYear;
    private NumericUpDown numYear;
    private Label lblError;
    private FlowLayoutPanel panelButtons;
    private Button btnCancel;
    private Button btnOk;
    private ErrorProvider errorProvider;
}

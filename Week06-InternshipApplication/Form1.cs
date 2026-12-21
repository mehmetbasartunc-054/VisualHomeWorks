using System.Text.RegularExpressions;

namespace Week06_InternshipApplication;

public class Form1 : Form
{
    private readonly MaskedTextBox mskStudentID = new() { Name = "mskStudentID", Left = 110, Top = 25, Width = 150, Mask = "00000000" };
    private readonly TextBox txtFullName = new() { Name = "txtFullName", Left = 110, Top = 60, Width = 150 };
    private readonly ComboBox cmbDepartment = new() { Name = "cmbDepartment", Left = 110, Top = 95, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker dtpStartDate = new() { Name = "dtpStartDate", Left = 110, Top = 25, Width = 150, Format = DateTimePickerFormat.Short };
    private readonly MaskedTextBox mskPhone = new() { Name = "mskPhone", Left = 110, Top = 60, Width = 150, Mask = "(000) 000 0000" };
    private readonly ComboBox cmbSector = new() { Name = "cmbSector", Left = 110, Top = 95, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnSubmit = new() { Name = "btnSubmit", Text = "Submit", Left = 120, Top = 280, Width = 100 };
    private readonly Button btnClear = new() { Name = "btnClear", Text = "Clear", Left = 240, Top = 280, Width = 100 };
    private readonly Label lblStatus = new() { Name = "lblStatus", Left = 20, Top = 325, Width = 480, Text = "Status: Ready" };

    public Form1()
    {
        Text = "Internship Application";
        ClientSize = new Size(530, 360);
        StartPosition = FormStartPosition.CenterScreen;

        var grpStudent = new GroupBox { Text = "Student", Left = 20, Top = 20, Width = 235, Height = 140 };
        var grpApplication = new GroupBox { Text = "Application", Left = 265, Top = 20, Width = 235, Height = 140 };
        grpStudent.Controls.Add(new Label { Text = "ID:", Left = 10, Top = 28, Width = 90 });
        grpStudent.Controls.Add(new Label { Text = "Name:", Left = 10, Top = 63, Width = 90 });
        grpStudent.Controls.Add(new Label { Text = "Department:", Left = 10, Top = 98, Width = 90 });
        grpStudent.Controls.AddRange(new Control[] { mskStudentID, txtFullName, cmbDepartment });
        grpApplication.Controls.Add(new Label { Text = "Start:", Left = 10, Top = 28, Width = 90 });
        grpApplication.Controls.Add(new Label { Text = "Phone:", Left = 10, Top = 63, Width = 90 });
        grpApplication.Controls.Add(new Label { Text = "Sector:", Left = 10, Top = 98, Width = 90 });
        grpApplication.Controls.AddRange(new Control[] { dtpStartDate, mskPhone, cmbSector });

        // Picker bounds: today .. today + 1 year (semantic validation also repeated in ValidateApplication).
        dtpStartDate.MinDate = DateTime.Today;
        dtpStartDate.MaxDate = DateTime.Today.AddYears(1);

        cmbDepartment.Items.AddRange(new object[] { "Computer Eng.", "Electrical Eng.", "Mechanical Eng.", "Civil Eng.", "Industrial Eng.", "Software Eng.", "Mechatronics", "Metallurgy" });
        cmbSector.Items.AddRange(new object[] { "Software", "Defense", "Automotive", "Energy", "Telecom", "Public" });

        Controls.AddRange(new Control[] { grpStudent, grpApplication, btnSubmit, btnClear, lblStatus });
        btnSubmit.Click += btnSubmit_Click;
        btnClear.Click += (s, e) => ClearForm();
        AcceptButton = btnSubmit;
    }

    private bool ValidateApplication(out string error)
    {
        // Format AND meaning for every field.
        if (!mskStudentID.MaskCompleted) { error = "Student ID must be 8 digits."; mskStudentID.Focus(); return false; }
        if (mskStudentID.Text.Trim('0').Length == 0) { error = "Student ID cannot be all zeros."; mskStudentID.Focus(); return false; }

        string name = txtFullName.Text.Trim();
        if (!Regex.IsMatch(name, @"^[\p{L}]+([ '\-][\p{L}]+)+$")) { error = "Enter first and last name (letters only)."; txtFullName.Focus(); return false; }

        if (cmbDepartment.SelectedIndex < 0) { error = "Select a department."; cmbDepartment.Focus(); return false; }

        DateTime start = dtpStartDate.Value.Date;
        if (start < DateTime.Today) { error = "Start date cannot be in the past."; dtpStartDate.Focus(); return false; }
        if (start > DateTime.Today.AddYears(1)) { error = "Start date must be within one year."; dtpStartDate.Focus(); return false; }

        if (!mskPhone.MaskCompleted) { error = "Phone number is incomplete."; mskPhone.Focus(); return false; }
        if (mskPhone.Text.TrimStart('(')[0] == '0') { error = "Area code cannot start with 0."; mskPhone.Focus(); return false; }

        if (cmbSector.SelectedIndex < 0) { error = "Select a sector."; cmbSector.Focus(); return false; }

        error = "";
        return true;
    }

    private void ClearForm()
    {
        mskStudentID.Clear();
        txtFullName.Clear();
        cmbDepartment.SelectedIndex = -1;
        cmbSector.SelectedIndex = -1;
        mskPhone.Clear();
        dtpStartDate.Value = DateTime.Today;
        lblStatus.Text = "Status: Ready";
        lblStatus.ForeColor = SystemColors.ControlText;
        mskStudentID.Focus();
    }

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (!ValidateApplication(out string error))
        {
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Text = "Status: " + error;
            return;
        }
        lblStatus.ForeColor = Color.SeaGreen;
        lblStatus.Text = $"Status: Application submitted for {txtFullName.Text.Trim()} ({cmbSector.SelectedItem}), start {dtpStartDate.Value:dd.MM.yyyy}.";
    }
}

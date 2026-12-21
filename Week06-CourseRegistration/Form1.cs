namespace Week06_CourseRegistration;

public class Form1 : Form
{
    private const int FeePerCourse = 100;

    private readonly TextBox txtStudentName = new() { Name = "txtStudentName", Left = 130, Top = 15, Width = 220 };
    private readonly TextBox txtStudentID = new() { Name = "txtStudentID", Left = 130, Top = 50, Width = 220 };
    private readonly ComboBox cmbLevel = new() { Name = "cmbLevel", Left = 130, Top = 85, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly GroupBox grpStudyType = new() { Text = "Study type", Left = 20, Top = 120, Width = 330, Height = 55 };
    private readonly RadioButton rdoFullTime = new() { Name = "rdoFullTime", Text = "Full-time", Left = 15, Top = 22, Checked = true };
    private readonly RadioButton rdoPartTime = new() { Name = "rdoPartTime", Text = "Part-time", Left = 150, Top = 22 };
    private readonly GroupBox grpSkills = new() { Text = "Skills", Left = 20, Top = 185, Width = 330, Height = 55 };
    private readonly CheckBox chkCSharp = new() { Name = "chkCSharp", Text = "C#", Left = 15, Top = 22, Width = 70 };
    private readonly CheckBox chkPython = new() { Name = "chkPython", Text = "Python", Left = 100, Top = 22, Width = 80 };
    private readonly CheckBox chkSQL = new() { Name = "chkSQL", Text = "SQL", Left = 195, Top = 22, Width = 70 };
    private readonly ListBox lstCourses = new() { Name = "lstCourses", Left = 20, Top = 270, Width = 330, Height = 90, SelectionMode = SelectionMode.MultiExtended };
    private readonly Button btnRegister = new() { Name = "btnRegister", Text = "Register", Left = 20, Top = 372, Width = 150 };
    private readonly Button btnClear = new() { Name = "btnClear", Text = "Clear", Left = 200, Top = 372, Width = 150 };
    private readonly Label lblResult = new() { Name = "lblResult", Left = 20, Top = 410, Width = 330, Height = 140, BorderStyle = BorderStyle.FixedSingle };

    public Form1()
    {
        Text = "Course Registration System";
        ClientSize = new Size(370, 565);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Student Name:", Left = 20, Top = 19, Width = 105 });
        Controls.Add(new Label { Text = "Student ID:", Left = 20, Top = 54, Width = 105 });
        Controls.Add(new Label { Text = "Level:", Left = 20, Top = 89, Width = 105 });
        Controls.Add(new Label { Text = "Courses (multi-select):", Left = 20, Top = 250, Width = 200 });

        cmbLevel.Items.AddRange(new object[] { "Freshman", "Sophomore", "Junior", "Senior" });
        lstCourses.Items.AddRange(new object[] { "CPE 317 Visual Programming", "CPE 323 Microprocessors", "CPE 331 Databases", "CPE 341 Networks", "MAT 201 Statistics" });

        grpStudyType.Controls.AddRange(new Control[] { rdoFullTime, rdoPartTime });
        grpSkills.Controls.AddRange(new Control[] { chkCSharp, chkPython, chkSQL });
        Controls.AddRange(new Control[] { txtStudentName, txtStudentID, cmbLevel, grpStudyType, grpSkills, lstCourses, btnRegister, btnClear, lblResult });

        btnRegister.Click += btnRegister_Click;
        btnClear.Click += btnClear_Click;
        lstCourses.SelectedIndexChanged += (s, e) => UpdateFeePreview();
        AcceptButton = btnRegister;
    }

    private void UpdateFeePreview()
    {
        int n = lstCourses.SelectedItems.Count;
        lblResult.Text = $"Selected Courses: {n}\nTotal Fee: {n * FeePerCourse} TL";
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        string name = txtStudentName.Text.Trim();
        string id = txtStudentID.Text.Trim();
        if (name.Length == 0) { Warn("Student name is required.", txtStudentName); return; }
        if (id.Length == 0 || !id.All(char.IsDigit)) { Warn("Student ID must contain digits only.", txtStudentID); return; }
        if (cmbLevel.SelectedIndex < 0) { Warn("Please choose an academic level.", cmbLevel); return; }
        if (lstCourses.SelectedItems.Count == 0) { Warn("Select at least one course.", lstCourses); return; }

        var skills = new List<string>();
        if (chkCSharp.Checked) skills.Add("C#");
        if (chkPython.Checked) skills.Add("Python");
        if (chkSQL.Checked) skills.Add("SQL");

        string studyType = rdoFullTime.Checked ? "Full-time" : "Part-time";
        int count = lstCourses.SelectedItems.Count;
        lblResult.Text =
            $"Name: {name} ({id})\n" +
            $"Level: {cmbLevel.SelectedItem} | {studyType}\n" +
            $"Skills: {(skills.Count == 0 ? "none" : string.Join(", ", skills))}\n" +
            $"Selected Courses: {count}\n" +
            $"Total Fee: {count * FeePerCourse} TL";
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtStudentName.Clear();
        txtStudentID.Clear();
        cmbLevel.SelectedIndex = -1;
        rdoFullTime.Checked = true;
        chkCSharp.Checked = chkPython.Checked = chkSQL.Checked = false;
        lstCourses.ClearSelected();
        lblResult.Text = "";
        txtStudentName.Focus();
    }

    private static void Warn(string message, Control target)
    {
        MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        target.Focus();
    }
}

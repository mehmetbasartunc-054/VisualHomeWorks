using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Week11_StudentDatabase;

public class Form1 : Form
{
    private readonly DataGridView dgvStudents = new()
    {
        Name = "dgvStudents", Left = 15, Top = 55, Width = 520, Height = 260, ReadOnly = true,
        AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false, RowHeadersVisible = false,
    };
    private readonly TextBox txtSearch = new() { Name = "txtSearch", Left = 70, Top = 15, Width = 250, PlaceholderText = "name, dept or id" };
    private readonly TextBox txtId = new() { Name = "txtId", Left = 560, Top = 55, Width = 160 };
    private readonly TextBox txtName = new() { Name = "txtName", Left = 560, Top = 105, Width = 160 };
    private readonly TextBox txtDepartment = new() { Name = "txtDepartment", Left = 560, Top = 155, Width = 160 };
    private readonly TextBox txtGpa = new() { Name = "txtGpa", Left = 560, Top = 205, Width = 160 };
    private readonly Button btnInsert = new() { Name = "btnInsert", Text = "Insert", Left = 560, Top = 245, Width = 75 };
    private readonly Button btnUpdate = new() { Name = "btnUpdate", Text = "Update", Left = 645, Top = 245, Width = 75 };
    private readonly Button btnDelete = new() { Name = "btnDelete", Text = "Delete", Left = 560, Top = 280, Width = 75 };
    private readonly Button btnClear = new() { Name = "btnClear", Text = "Clear", Left = 645, Top = 280, Width = 75 };
    private readonly Label lblCount = new() { Name = "lblCount", Left = 15, Top = 330, Width = 400 };

    public Form1()
    {
        Text = "Student Database (SQLite)";
        ClientSize = new Size(740, 360);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Search:", Left = 15, Top = 19, Width = 50 });
        Controls.Add(new Label { Text = "Student ID", Left = 560, Top = 37, Width = 160 });
        Controls.Add(new Label { Text = "Full name", Left = 560, Top = 87, Width = 160 });
        Controls.Add(new Label { Text = "Department", Left = 560, Top = 137, Width = 160 });
        Controls.Add(new Label { Text = "GPA (0 - 4)", Left = 560, Top = 187, Width = 160 });
        Controls.AddRange(new Control[] { dgvStudents, txtSearch, txtId, txtName, txtDepartment, txtGpa, btnInsert, btnUpdate, btnDelete, btnClear, lblCount });

        Db.Initialize();
        LoadGrid();

        txtSearch.TextChanged += (s, e) => LoadGrid();
        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
        btnInsert.Click += btnInsert_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += (s, e) => ClearInputs();
    }

    private void LoadGrid()
    {
        dgvStudents.DataSource = Db.GetAll(txtSearch.Text);
        lblCount.Text = $"Students: {Db.Count()}   |   DB: {Db.DbPath}";
    }

    private void ClearInputs()
    {
        txtId.Clear(); txtName.Clear(); txtDepartment.Clear(); txtGpa.Clear();
        txtId.ReadOnly = false;
        dgvStudents.ClearSelection();
    }

    private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is Student s)
        {
            txtId.Text = s.Id.ToString();
            txtName.Text = s.FullName;
            txtDepartment.Text = s.Department;
            txtGpa.Text = s.Gpa.ToString(CultureInfo.CurrentCulture);
            txtId.ReadOnly = true;   // the key is never edited
        }
    }

    private bool TryReadInputs(out Student student)
    {
        student = new Student(0, "", "", 0);
        if (!int.TryParse(txtId.Text, out int id) || id <= 0) { Warn("ID must be a positive whole number.", txtId); return false; }
        string name = txtName.Text.Trim();
        if (name.Length == 0) { Warn("Name cannot be empty.", txtName); return false; }
        string dept = txtDepartment.Text.Trim();
        if (dept.Length == 0) { Warn("Department cannot be empty.", txtDepartment); return false; }
        if (!decimal.TryParse(txtGpa.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal gpa) || gpa < 0 || gpa > 4)
        { Warn("GPA must be a decimal between 0 and 4.", txtGpa); return false; }
        student = new Student(id, name, dept, gpa);
        return true;
    }

    private void btnInsert_Click(object? sender, EventArgs e)
    {
        if (!TryReadInputs(out Student s)) return;
        try { Db.Insert(s); }
        catch (SqliteException ex) { Warn("Insert failed: " + ex.Message, txtId); return; }
        LoadGrid(); ClearInputs();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!TryReadInputs(out Student s)) return;
        if (Db.Update(s) == 0) { Warn("No student with that ID.", txtId); return; }
        LoadGrid();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out int id)) { Warn("Select a student first.", dgvStudents); return; }
        if (MessageBox.Show($"Delete student {id}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Db.Delete(id);
        LoadGrid(); ClearInputs();
    }

    private static void Warn(string msg, Control c)
    {
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        c.Focus();
    }
}

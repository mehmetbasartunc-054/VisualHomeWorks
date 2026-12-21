namespace Week07_LibraryManagement;

public class Form1 : Form
{
    private const string CsvFile = "library.csv";

    private readonly DataGridView dgvBooks = new()
    {
        Name = "dgvBooks", Left = 15, Top = 15, Width = 640, Height = 280,
        ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
    };
    private readonly Button btnAdd = new() { Name = "btnAdd", Text = "Borrow book...", Left = 15, Top = 310, Width = 120 };
    private readonly Button btnReturn = new() { Name = "btnReturn", Text = "Return selected", Left = 145, Top = 310, Width = 120 };
    private readonly Button btnSave = new() { Name = "btnSave", Text = "Save CSV", Left = 400, Top = 310, Width = 120 };
    private readonly Button btnLoad = new() { Name = "btnLoad", Text = "Load CSV", Left = 535, Top = 310, Width = 120 };
    private readonly Label lblStatus = new() { Name = "lblStatus", Left = 15, Top = 350, Width = 640 };
    private readonly ToolTip toolTip1 = new();

    public Form1()
    {
        Text = "Library Book Management";
        ClientSize = new Size(670, 380);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.AddRange(new Control[] { dgvBooks, btnAdd, btnReturn, btnSave, btnLoad, lblStatus });

        dgvBooks.Columns.Add("Title", "Title");
        dgvBooks.Columns.Add("Member", "Member");
        dgvBooks.Columns.Add("Borrowed", "Borrowed on");
        dgvBooks.Columns.Add("Due", "Due back");

        toolTip1.SetToolTip(btnAdd, "Opens the borrow dialog; due date follows the weekend rule");
        toolTip1.SetToolTip(btnReturn, "Removes the selected rows from the list");
        toolTip1.SetToolTip(btnSave, "Writes the list to library.csv");
        toolTip1.SetToolTip(btnLoad, "Reads library.csv back into the grid");

        btnAdd.Click += btnAdd_Click;
        btnReturn.Click += btnReturn_Click;
        btnSave.Click += btnSave_Click;
        btnLoad.Click += btnLoad_Click;
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        dgvBooks.Rows.Clear();
        foreach (Book b in AppData.Books)
            dgvBooks.Rows.Add(b.Title, b.Member, b.BorrowedOn.ToShortDateString(), b.DueDate.ToLongDateString());
        lblStatus.Text = $"{AppData.Books.Count} book(s) on loan.";
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new AddBookForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
        {
            AppData.Books.Add(dlg.Result);
            RefreshGrid();
        }
    }

    private void btnReturn_Click(object? sender, EventArgs e)
    {
        var indexes = dgvBooks.SelectedRows.Cast<DataGridViewRow>().Select(r => r.Index).OrderByDescending(i => i).ToList();
        if (indexes.Count == 0) { lblStatus.Text = "Select a row first."; return; }
        foreach (int i in indexes) AppData.Books.RemoveAt(i);
        RefreshGrid();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var lines = AppData.Books.Select(b => $"{Escape(b.Title)},{Escape(b.Member)},{b.BorrowedOn:yyyy-MM-dd}");
        File.WriteAllLines(CsvFile, lines);
        lblStatus.Text = $"Saved {AppData.Books.Count} row(s) to {Path.GetFullPath(CsvFile)}";
    }

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        if (!File.Exists(CsvFile)) { lblStatus.Text = "library.csv not found."; return; }
        AppData.Books.Clear();
        foreach (string line in File.ReadAllLines(CsvFile))
        {
            string[] p = line.Split(',');
            if (p.Length < 3 || !DateTime.TryParse(p[2], out DateTime d)) continue;
            AppData.Books.Add(new Book { Title = Unescape(p[0]), Member = Unescape(p[1]), BorrowedOn = d });
        }
        RefreshGrid();
    }

    // Commas inside text would break Split(','), so they are swapped for a safe character.
    private static string Escape(string s) => s.Replace(',', ';');
    private static string Unescape(string s) => s;
}

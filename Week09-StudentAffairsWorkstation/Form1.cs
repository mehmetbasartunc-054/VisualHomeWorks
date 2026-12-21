using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Week09_StudentAffairsWorkstation;

/// <summary>KBU Student Affairs Workstation - Lab 9 (all seven control groups) + A1-A4.</summary>
public class Form1 : Form
{
    // master data and the BindingSource triangle (list -> BindingSource -> grid + navigator)
    private readonly List<Student> allStudents = new();
    private readonly BindingSource bindingSource1 = new();
    private readonly BindingNavigator bindingNavigator1 = new();
    private readonly DataGridView dgvStudents = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
    };

    // 3 menus / toolbars
    private readonly MenuStrip menuStrip1 = new();
    private readonly ToolStrip toolStrip1 = new();
    private readonly StatusStrip statusStrip1 = new();
    private readonly ToolStripStatusLabel lblStatus = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft, Text = "Ready" };
    private readonly ToolStripStatusLabel lblRecords = new() { Text = "records: 0" };
    private readonly ToolStripStatusLabel lblClock = new();
    private readonly ToolStripProgressBar progressBar = new() { Visible = false, Width = 120 };
    private readonly ContextMenuStrip contextMenuStrip1 = new();
    private ToolStripMenuItem ctxEdit = null!, ctxDelete = null!, ctxCopyEmail = null!;

    // 2 containers
    private readonly TabControl tabControl1 = new() { Dock = DockStyle.Fill };
    private readonly SplitContainer splitContainer1 = new() { Dock = DockStyle.Fill };

    // 1 standard controls
    private readonly TextBox txtSearch = new() { Width = 180, PlaceholderText = "search name / email" };
    private readonly ComboBox cmbFilter = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtName = new();
    private readonly ComboBox cmbDept = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown numLevel = new() { Minimum = 1, Maximum = 6, Value = 1 };
    private readonly DateTimePicker dtpEnrolled = new() { Format = DateTimePickerFormat.Short };
    private readonly TextBox txtGpa = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtNotes = new() { Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
    private readonly Button btnApply = new() { Text = "Apply changes" };
    private readonly Button btnNew = new() { Text = "New" };

    // 5 dialogs, 6 components, 7 printing
    private readonly OpenFileDialog openFileDialog1 = new() { Filter = "CSV files|*.csv|All files|*.*", Title = "Import students" };
    private readonly SaveFileDialog saveFileDialog1 = new() { Filter = "CSV files|*.csv", Title = "Export students", FileName = "students.csv" };
    private readonly FontDialog fontDialog1 = new();
    private readonly ColorDialog colorDialog1 = new();
    private readonly System.Windows.Forms.Timer timer1 = new() { Interval = 1000 };
    private readonly BackgroundWorker backgroundWorker1 = new() { WorkerReportsProgress = true };
    private readonly ErrorProvider errorProvider1 = new();
    private readonly ToolTip toolTip1 = new();
    private readonly NotifyIcon notifyIcon1 = new() { Icon = SystemIcons.Application, Text = "Student Affairs Workstation", Visible = true };
    private readonly PrintDocument printDocument1 = new();
    private readonly PrintPreviewDialog printPreviewDialog1 = new() { Width = 900, Height = 700 };
    private int printIndex, printPage;
    private readonly Label lblPreview = new() { Text = "Sample text - font & color preview", AutoSize = true };
    private readonly CheckBox chkClock = new() { Text = "Show clock", Checked = true, AutoSize = true };

    private static readonly string[] Departments = { "CENG", "EENG", "MENG", "CIVE", "INDE", "MECH" };
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private Student? Current => bindingSource1.Current as Student;

    public Form1()
    {
        Text = "KBU Student Affairs Workstation";
        ClientSize = new Size(1000, 620);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        BuildMenus();
        BuildToolStrip();
        BuildStatusStrip();
        BuildLayout();         // Phase 1: skeleton and containers
        BuildDataCore();       // Phase 2: data triangle
        BuildContextMenu();    // Phase 3
        BuildComponents();     // Phase 4/5

        SeedData();
        ApplyFilter();
        SetStatus("Ready");
    }

    // ---------- Phase 1: skeleton & containers ----------
    private void BuildLayout()
    {
        var tabData = new TabPage("Data");
        var tabPrefs = new TabPage("Preferences");
        tabControl1.TabPages.AddRange(new[] { tabData, tabPrefs });

        // data tab: SplitContainer (master left, detail right)
        Load += (s, e) => splitContainer1.SplitterDistance = 560;
        tabData.Controls.Add(splitContainer1);

        var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(4) };
        filterBar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Margin = new Padding(3, 6, 3, 0) });
        filterBar.Controls.Add(txtSearch);
        filterBar.Controls.Add(new Label { Text = "Dept:", AutoSize = true, Margin = new Padding(10, 6, 3, 0) });
        filterBar.Controls.Add(cmbFilter);

        bindingNavigator1.Dock = DockStyle.Bottom;
        splitContainer1.Panel1.Controls.Add(dgvStudents);
        splitContainer1.Panel1.Controls.Add(filterBar);
        splitContainer1.Panel1.Controls.Add(bindingNavigator1);

        // detail panel inside a GroupBox
        var grpDetail = new GroupBox { Text = "Student detail", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void Row(string label, Control c)
        {
            c.Dock = DockStyle.Top;
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
            layout.Controls.Add(c);
        }
        Row("Name", txtName); Row("Dept", cmbDept); Row("Level", numLevel); Row("Enrolled", dtpEnrolled);
        Row("GPA", txtGpa); Row("E-mail", txtEmail); Row("Notes", txtNotes);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, FlowDirection = FlowDirection.LeftToRight };
        buttons.Controls.AddRange(new Control[] { btnApply, btnNew });
        layout.Controls.Add(new Label());
        layout.Controls.Add(buttons);
        grpDetail.Controls.Add(layout);
        splitContainer1.Panel2.Controls.Add(grpDetail);

        // preferences tab
        var grpAppearance = new GroupBox { Text = "Appearance", Left = 15, Top = 15, Width = 420, Height = 150 };
        var btnFont = new Button { Text = "Font...", Left = 15, Top = 25, Width = 90 };
        var btnColor = new Button { Text = "Color...", Left = 115, Top = 25, Width = 90 };
        lblPreview.Left = 15; lblPreview.Top = 70;
        grpAppearance.Controls.AddRange(new Control[] { btnFont, btnColor, lblPreview });
        var grpClock = new GroupBox { Text = "Status bar", Left = 15, Top = 180, Width = 420, Height = 70 };
        chkClock.Left = 15; chkClock.Top = 28;
        grpClock.Controls.Add(chkClock);
        tabPrefs.Controls.AddRange(new Control[] { grpAppearance, grpClock });
        btnFont.Click += (s, e) => ChooseFont();
        btnColor.Click += (s, e) => ChooseColor();
        chkClock.CheckedChanged += (s, e) => { lblClock.Visible = chkClock.Checked; if (chkClock.Checked) timer1.Start(); else timer1.Stop(); };

        Controls.Add(tabControl1);
        Controls.Add(toolStrip1);
        Controls.Add(menuStrip1);
        Controls.Add(statusStrip1);
        MainMenuStrip = menuStrip1;
    }

    // ---------- Phase 2: the data core ----------
    private void BuildDataCore()
    {
        cmbFilter.Items.Add("(all)");
        cmbFilter.Items.AddRange(Departments);
        cmbFilter.SelectedIndex = 0;
        cmbDept.Items.AddRange(Departments);

        bindingNavigator1.AddStandardItems();
        bindingNavigator1.BindingSource = bindingSource1;   // navigator <-> BindingSource
        dgvStudents.DataSource = bindingSource1;            // grid <-> BindingSource
        bindingNavigator1.AddNewItem = null;                // adding goes through "New"/Apply so validation stays in one place
        bindingNavigator1.DeleteItem = null;
        var navAdd = new ToolStripButton("+") { ToolTipText = "New student" };
        var navDel = new ToolStripButton("✕") { ToolTipText = "Delete current student" };
        navAdd.Click += (s, e) => NewStudent();
        navDel.Click += (s, e) => DeleteCurrent();
        bindingNavigator1.Items.AddRange(new ToolStripItem[] { new ToolStripSeparator(), navAdd, navDel });

        bindingSource1.CurrentChanged += (s, e) => LoadDetail();
        txtSearch.TextChanged += (s, e) => ApplyFilter();
        cmbFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
        btnApply.Click += (s, e) => ApplyDetail();
        btnNew.Click += (s, e) => NewStudent();
        dgvStudents.CellDoubleClick += (s, e) => txtName.Focus();

        // validation: ErrorProvider on GPA and e-mail (A2), also on name
        txtGpa.Validating += (s, e) => ValidateGpa();
        txtEmail.Validating += (s, e) => ValidateEmail();
        txtName.Validating += (s, e) => ValidateName();
    }

    private void SeedData()
    {
        string[] names = { "Ayşe Yılmaz", "Can Demir", "Zeynep Kaya", "Mehmet Öztürk", "Elif Şahin", "Burak Arslan", "Selin Çelik", "Emre Aydın", "Deniz Koç", "Gamze Polat", "Ali Veli", "Hakan Tuna", "Merve Er", "Oğuz Sönmez", "Pelin Kurt" };
        var rnd = new Random(7);
        for (int i = 0; i < names.Length; i++)
        {
            allStudents.Add(new Student
            {
                Name = names[i], Dept = Departments[i % 3], Gpa = Math.Round((decimal)(1.8 + rnd.NextDouble() * 2.2), 2),
                Level = 1 + i % 4, Enrolled = new DateTime(2023 + i % 3, 9, 1 + i), Email = $"student{i + 1}@karabuk.edu.tr", Notes = "",
            });
        }
    }

    private void ApplyFilter()
    {
        string q = txtSearch.Text.Trim();
        string dept = cmbFilter.SelectedIndex > 0 ? cmbFilter.Text : "";
        var view = allStudents.Where(s =>
            (dept == "" || s.Dept == dept) &&
            (q == "" || s.Name.Contains(q, StringComparison.CurrentCultureIgnoreCase) || s.Email.Contains(q, StringComparison.CurrentCultureIgnoreCase))).ToList();
        bindingSource1.DataSource = new BindingList<Student>(view);
        lblRecords.Text = $"records: {view.Count} / {allStudents.Count}";
        LoadDetail();
    }

    private void LoadDetail()
    {
        errorProvider1.Clear();
        Student? s = Current;
        bool has = s != null;
        foreach (Control c in new Control[] { txtName, cmbDept, numLevel, dtpEnrolled, txtGpa, txtEmail, txtNotes, btnApply }) c.Enabled = has;
        if (s == null) return;
        txtName.Text = s.Name;
        cmbDept.SelectedItem = s.Dept;
        numLevel.Value = Math.Clamp(s.Level, 1, 6);
        dtpEnrolled.Value = s.Enrolled < dtpEnrolled.MinDate ? dtpEnrolled.MinDate : s.Enrolled;
        txtGpa.Text = s.Gpa.ToString("0.00", CultureInfo.CurrentCulture);
        txtEmail.Text = s.Email;
        txtNotes.Text = s.Notes;
    }

    private bool ValidateName()
    {
        bool ok = txtName.Text.Trim().Length > 0;
        errorProvider1.SetError(txtName, ok ? "" : "Name is required");
        return ok;
    }

    private bool ValidateGpa()
    {
        bool ok = decimal.TryParse(txtGpa.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal g) && g >= 0 && g <= 4;
        errorProvider1.SetError(txtGpa, ok ? "" : "GPA must be a number between 0.00 and 4.00");
        return ok;
    }

    private bool ValidateEmail()
    {
        bool ok = txtEmail.Text.Trim().Length == 0 || EmailRegex.IsMatch(txtEmail.Text.Trim());
        errorProvider1.SetError(txtEmail, ok ? "" : "E-mail must look like name@domain.tld");
        return ok;
    }

    private void ApplyDetail()
    {
        Student? s = Current;
        if (s == null) return;
        // never a silent failure: every error is reported on the status strip
        if (!(ValidateName() & ValidateGpa() & ValidateEmail())) { SetStatus("Not saved: fix the highlighted fields.", true); return; }
        if (cmbDept.SelectedItem == null) { SetStatus("Not saved: choose a department.", true); return; }
        s.Name = txtName.Text.Trim();
        s.Dept = (string)cmbDept.SelectedItem;
        s.Level = (int)numLevel.Value;
        s.Enrolled = dtpEnrolled.Value.Date;
        s.Gpa = decimal.Parse(txtGpa.Text, NumberStyles.Number, CultureInfo.CurrentCulture);
        s.Email = txtEmail.Text.Trim();
        s.Notes = txtNotes.Text;
        bindingSource1.ResetCurrentItem();       // push edits to grid/navigator (EndEdit discipline)
        SetStatus($"Saved {s.Name}.");
    }

    private void NewStudent()
    {
        var s = new Student { Name = "New student", Dept = Departments[0], Gpa = 0, Level = 1, Enrolled = DateTime.Today };
        allStudents.Add(s);
        cmbFilter.SelectedIndex = 0; txtSearch.Clear();
        ApplyFilter();
        bindingSource1.Position = bindingSource1.IndexOf(s);
        tabControl1.SelectedIndex = 0;
        txtName.Focus(); txtName.SelectAll();
        SetStatus("New student added - edit the details and press Apply.");
    }

    private void DeleteCurrent()
    {
        Student? s = Current;
        if (s == null) { SetStatus("Nothing to delete.", true); return; }
        if (MessageBox.Show($"Delete {s.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        allStudents.Remove(s);
        ApplyFilter();
        SetStatus($"Deleted {s.Name}.");
    }

    // ---------- Phase 3: command surface ----------
    private ToolStripMenuItem Item(string text, Keys keys, EventHandler onClick)
    {
        var mi = new ToolStripMenuItem(text) { ShortcutKeys = keys };
        mi.Click += onClick;
        return mi;
    }

    private void BuildMenus()
    {
        var file = new ToolStripMenuItem("&File");
        file.DropDownItems.Add(Item("&Import CSV...", Keys.Control | Keys.O, (s, e) => ImportCsv()));
        file.DropDownItems.Add(Item("&Export CSV...", Keys.Control | Keys.S, (s, e) => ExportCsv()));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(Item("&Print preview...", Keys.Control | Keys.P, (s, e) => ShowPrintPreview()));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(Item("E&xit", Keys.Alt | Keys.F4, (s, e) => Close()));

        var edit = new ToolStripMenuItem("&Edit");
        edit.DropDownItems.Add(Item("&New student", Keys.Control | Keys.N, (s, e) => NewStudent()));
        edit.DropDownItems.Add(Item("&Delete student", Keys.Control | Keys.D, (s, e) => DeleteCurrent()));
        edit.DropDownItems.Add(Item("&Apply changes", Keys.Control | Keys.Enter, (s, e) => ApplyDetail()));

        var tools = new ToolStripMenuItem("&Tools");
        tools.DropDownItems.Add(Item("&Font...", Keys.Control | Keys.F, (s, e) => ChooseFont()));
        tools.DropDownItems.Add(Item("&Color...", Keys.Control | Keys.K, (s, e) => ChooseColor()));

        var help = new ToolStripMenuItem("&Help");
        help.DropDownItems.Add(Item("&About", Keys.F1, (s, e) =>
            MessageBox.Show("KBU Student Affairs Workstation\nCPE 317 - Week 9", "About", MessageBoxButtons.OK, MessageBoxIcon.Information)));

        menuStrip1.Items.AddRange(new ToolStripItem[] { file, edit, tools, help });
    }

    private void BuildToolStrip()
    {
        ToolStripButton Btn(string text, string tip, EventHandler h)
        {
            var b = new ToolStripButton(text) { ToolTipText = tip, DisplayStyle = ToolStripItemDisplayStyle.Text };
            b.Click += h;
            return b;
        }
        toolStrip1.Items.AddRange(new ToolStripItem[]
        {
            Btn("⤓ Import", "Import students from CSV", (s, e) => ImportCsv()),
            Btn("⤒ Export", "Export students to CSV", (s, e) => ExportCsv()),
            Btn("✎ New", "Add a new student", (s, e) => NewStudent()),
            Btn("⎙ Print", "Preview the student report", (s, e) => ShowPrintPreview()),
        });
    }

    private void BuildStatusStrip()
    {
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar, lblRecords, lblClock });
    }

    private void BuildContextMenu()
    {
        ctxEdit = new ToolStripMenuItem("Edit");
        ctxDelete = new ToolStripMenuItem("Delete");
        ctxCopyEmail = new ToolStripMenuItem("Copy e-mail");
        ctxEdit.Click += (s, e) => { txtName.Focus(); txtName.SelectAll(); };
        ctxDelete.Click += (s, e) => DeleteCurrent();
        ctxCopyEmail.Click += (s, e) => { if (Current is { Email.Length: > 0 }) { Clipboard.SetText(Current.Email); SetStatus("E-mail copied."); } };
        contextMenuStrip1.Items.AddRange(new ToolStripItem[] { ctxEdit, ctxDelete, new ToolStripSeparator(), ctxCopyEmail });
        // adaptive: items depend on the row under the cursor
        contextMenuStrip1.Opening += (s, e) =>
        {
            Student? cur = Current;
            ctxEdit.Enabled = ctxDelete.Enabled = cur != null;
            ctxEdit.Text = cur != null ? $"Edit {cur.Name}" : "Edit";
            ctxDelete.Text = cur != null ? $"Delete {cur.Name}" : "Delete";
            ctxCopyEmail.Enabled = cur != null && cur.Email.Length > 0;
        };
        dgvStudents.ContextMenuStrip = contextMenuStrip1;
        // right-click selects the row under the cursor first
        dgvStudents.CellMouseDown += (s, e) =>
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0) { dgvStudents.ClearSelection(); dgvStudents.Rows[e.RowIndex].Selected = true; bindingSource1.Position = e.RowIndex; }
        };
    }

    // ---------- Phase 4/5: components, dialogs, worker, printing ----------
    private void BuildComponents()
    {
        timer1.Tick += (s, e) => lblClock.Text = "⏱ " + DateTime.Now.ToString("HH:mm:ss");
        lblClock.Text = "⏱ " + DateTime.Now.ToString("HH:mm:ss");
        timer1.Start();

        toolTip1.SetToolTip(txtGpa, "GPA between 0.00 and 4.00");
        toolTip1.SetToolTip(txtEmail, "Optional; format name@domain.tld");
        toolTip1.SetToolTip(txtSearch, "Filters the grid by name or e-mail");
        toolTip1.SetToolTip(btnApply, "Validate and save the changes (Ctrl+Enter)");

        backgroundWorker1.DoWork += BackgroundWorker1_DoWork;
        backgroundWorker1.ProgressChanged += (s, e) => { progressBar.Value = e.ProgressPercentage; SetStatus($"Importing... {e.ProgressPercentage}%"); };
        backgroundWorker1.RunWorkerCompleted += BackgroundWorker1_Completed;

        printDocument1.BeginPrint += (s, e) => { printIndex = 0; printPage = 0; };
        printDocument1.PrintPage += PrintDocument1_PrintPage;
        printPreviewDialog1.Document = printDocument1;

        FormClosing += (s, e) => { timer1.Stop(); notifyIcon1.Visible = false; notifyIcon1.Dispose(); };
        notifyIcon1.DoubleClick += (s, e) => { WindowState = FormWindowState.Normal; Activate(); };
    }

    private void ChooseFont()
    {
        fontDialog1.Font = Font;
        if (fontDialog1.ShowDialog() == DialogResult.OK)
        {
            dgvStudents.Font = fontDialog1.Font; txtNotes.Font = fontDialog1.Font; lblPreview.Font = fontDialog1.Font;
            SetStatus($"Font: {fontDialog1.Font.Name} {fontDialog1.Font.SizeInPoints:0}pt");
        }
    }

    private void ChooseColor()
    {
        if (colorDialog1.ShowDialog() == DialogResult.OK)
        {
            dgvStudents.BackgroundColor = colorDialog1.Color;
            dgvStudents.DefaultCellStyle.BackColor = colorDialog1.Color;
            lblPreview.ForeColor = colorDialog1.Color;
            SetStatus($"Grid color: {colorDialog1.Color.Name}");
        }
    }

    private void ExportCsv()
    {
        if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;
        try
        {
            var lines = new List<string> { Csv.Header };
            lines.AddRange(allStudents.Select(Csv.ToLine));
            File.WriteAllLines(saveFileDialog1.FileName, lines, new System.Text.UTF8Encoding(true));
            SetStatus($"Exported {allStudents.Count} students to {Path.GetFileName(saveFileDialog1.FileName)}.");
        }
        catch (Exception ex) { SetStatus("Export failed: " + ex.Message, true); }
    }

    private void ImportCsv()
    {
        if (backgroundWorker1.IsBusy) { SetStatus("Import already running.", true); return; }
        if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
        progressBar.Value = 0; progressBar.Visible = true;
        backgroundWorker1.RunWorkerAsync(openFileDialog1.FileName);   // no frozen window
    }

    private void BackgroundWorker1_DoWork(object? sender, DoWorkEventArgs e)
    {
        string[] lines = File.ReadAllLines((string)e.Argument!);
        var result = new List<Student>();
        int bad = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (i == 0 && lines[i].StartsWith("Name,", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            Student? s = Csv.Parse(lines[i]);
            if (s == null) bad++; else result.Add(s);
            if (i % 10 == 0) Thread.Sleep(5);   // keep the progress bar visible for tiny files
            backgroundWorker1.ReportProgress((i + 1) * 100 / lines.Length);
        }
        e.Result = (result, bad);
    }

    private void BackgroundWorker1_Completed(object? sender, RunWorkerCompletedEventArgs e)
    {
        progressBar.Visible = false;
        if (e.Error != null) { SetStatus("Import failed: " + e.Error.Message, true); return; }
        var (students, bad) = ((List<Student>, int))e.Result!;
        allStudents.AddRange(students);
        ApplyFilter();
        SetStatus($"Imported {students.Count} students" + (bad > 0 ? $", skipped {bad} invalid line(s)." : "."), bad > 0);
        notifyIcon1.ShowBalloonTip(2000, "Import finished", $"{students.Count} students imported.", ToolTipIcon.Info);
    }

    // ---------- A4: paged report, header on every page, margins honoured ----------
    private void ShowPrintPreview()
    {
        if (allStudents.Count == 0) { SetStatus("Nothing to print.", true); return; }
        printPreviewDialog1.ShowDialog(this);
    }

    private void PrintDocument1_PrintPage(object? sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        Rectangle m = e.MarginBounds;
        using var title = new Font("Segoe UI", 14, FontStyle.Bold);
        using var head = new Font("Segoe UI", 10, FontStyle.Bold);
        using var body = new Font("Segoe UI", 10);
        printPage++;

        int y = m.Top;
        g.DrawString("KBU Student Report", title, Brushes.Black, m.Left, y);
        g.DrawString($"Page {printPage}", body, Brushes.Black, m.Right - 60, y + 6);
        y += (int)title.GetHeight(g) + 8;

        int[] x = { m.Left, m.Left + 200, m.Left + 280, m.Left + 340, m.Left + 440 };
        string[] cols = { "Name", "Dept", "GPA", "Level", "E-mail" };
        for (int c = 0; c < cols.Length; c++) g.DrawString(cols[c], head, Brushes.Black, x[c], y);   // header on every page
        y += (int)head.GetHeight(g) + 4;
        g.DrawLine(Pens.Black, m.Left, y, m.Right, y);
        y += 4;

        int lineH = (int)body.GetHeight(g) + 4;
        while (printIndex < allStudents.Count && y + lineH <= m.Bottom)
        {
            Student s = allStudents[printIndex++];
            g.DrawString(s.Name, body, Brushes.Black, x[0], y);
            g.DrawString(s.Dept, body, Brushes.Black, x[1], y);
            g.DrawString(s.Gpa.ToString("0.00"), body, Brushes.Black, x[2], y);
            g.DrawString(s.Level.ToString(), body, Brushes.Black, x[3], y);
            g.DrawString(s.Email, body, Brushes.Black, new RectangleF(x[4], y, m.Right - x[4], lineH));
            y += lineH;
        }
        e.HasMorePages = printIndex < allStudents.Count;
    }

    private void SetStatus(string text, bool error = false)
    {
        lblStatus.ForeColor = error ? Color.Firebrick : SystemColors.ControlText;
        lblStatus.Text = text;
    }
}

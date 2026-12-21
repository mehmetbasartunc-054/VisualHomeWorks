namespace Week07_LibraryManagement;

/// <summary>Second form, opened with ShowDialog; returns the new Book through the Result property.</summary>
public class AddBookForm : Form
{
    private readonly TextBox txtTitle = new() { Left = 110, Top = 20, Width = 220 };
    private readonly TextBox txtMember = new() { Left = 110, Top = 55, Width = 220 };
    private readonly DateTimePicker dtpBorrowed = new() { Left = 110, Top = 90, Width = 220, Value = DateTime.Today };
    private readonly Label lblDue = new() { Left = 110, Top = 125, Width = 250 };
    private readonly Button btnOk = new() { Text = "Add", Left = 110, Top = 160, Width = 100 };
    private readonly Button btnCancel = new() { Text = "Cancel", Left = 230, Top = 160, Width = 100, DialogResult = DialogResult.Cancel };
    private readonly ErrorProvider errorProvider1 = new();

    public Book? Result { get; private set; }

    public AddBookForm()
    {
        Text = "Borrow a Book";
        ClientSize = new Size(360, 205);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        Controls.Add(new Label { Text = "Title:", Left = 20, Top = 24, Width = 85 });
        Controls.Add(new Label { Text = "Member:", Left = 20, Top = 59, Width = 85 });
        Controls.Add(new Label { Text = "Borrowed on:", Left = 20, Top = 94, Width = 85 });
        Controls.Add(new Label { Text = "Due back:", Left = 20, Top = 125, Width = 85 });
        Controls.AddRange(new Control[] { txtTitle, txtMember, dtpBorrowed, lblDue, btnOk, btnCancel });
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        dtpBorrowed.ValueChanged += (s, e) => UpdateDue();
        btnOk.Click += btnOk_Click;
        UpdateDue();
    }

    private void UpdateDue() =>
        lblDue.Text = new Book { BorrowedOn = dtpBorrowed.Value.Date }.DueDate.ToLongDateString();

    private void btnOk_Click(object? sender, EventArgs e)
    {
        errorProvider1.Clear();
        bool ok = true;
        if (txtTitle.Text.Trim() == "") { errorProvider1.SetError(txtTitle, "Title is required"); ok = false; }
        if (txtMember.Text.Trim() == "") { errorProvider1.SetError(txtMember, "Member is required"); ok = false; }
        if (!ok) return;
        Result = new Book { Title = txtTitle.Text.Trim(), Member = txtMember.Text.Trim(), BorrowedOn = dtpBorrowed.Value.Date };
        DialogResult = DialogResult.OK;
    }
}

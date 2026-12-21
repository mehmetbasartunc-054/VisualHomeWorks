namespace Week05_HelloGUI;

public class Form1 : Form
{
    private readonly TextBox txtName = new() { Name = "txtName", Left = 110, Top = 20, Width = 200 };
    private readonly Button btnSayHello = new() { Name = "btnSayHello", Text = "Say Hello", Left = 110, Top = 60, Width = 200 };
    private readonly Label lblResult = new() { Name = "lblResult", Left = 110, Top = 105, Width = 250, Text = "Result: ____" };

    public Form1()
    {
        Text = "HelloGUI";
        ClientSize = new Size(380, 150);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Name:", Left = 20, Top = 24, Width = 80 });
        Controls.AddRange(new Control[] { txtName, btnSayHello, lblResult });
        btnSayHello.Click += btnSayHello_Click;
    }

    private void btnSayHello_Click(object? sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        lblResult.Text = name.Length == 0 ? "Please type your name." : $"Hello, {name}!";
    }
}

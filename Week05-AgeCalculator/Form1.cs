namespace Week05_AgeCalculator;

public class Form1 : Form
{
    private readonly TextBox txtName = new() { Name = "txtName", Left = 120, Top = 20, Width = 200 };
    private readonly TextBox txtBirthYear = new() { Name = "txtBirthYear", Left = 120, Top = 55, Width = 200 };
    private readonly Button btnCalculate = new() { Name = "btnCalculate", Text = "Calculate", Left = 120, Top = 90, Width = 200 };
    private readonly Label lblResult = new() { Name = "lblResult", Left = 20, Top = 135, Width = 340, Height = 40, Text = "Result" };

    public Form1()
    {
        Text = "Age Calculator";
        ClientSize = new Size(380, 190);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Name:", Left = 20, Top = 24, Width = 90 });
        Controls.Add(new Label { Text = "Birth Year:", Left = 20, Top = 59, Width = 90 });
        Controls.AddRange(new Control[] { txtName, txtBirthYear, btnCalculate, lblResult });
        btnCalculate.Click += btnCalculate_Click;
    }

    private void btnCalculate_Click(object? sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        // TryParse instead of int.Parse: "abc" must not crash the application.
        if (!int.TryParse(txtBirthYear.Text, out int birthYear))
        {
            lblResult.Text = "Birth year must be a whole number.";
            return;
        }
        int currentYear = DateTime.Now.Year;
        if (birthYear < 1900 || birthYear > currentYear)
        {
            lblResult.Text = $"Birth year must be between 1900 and {currentYear}.";
            return;
        }
        int age = currentYear - birthYear;
        lblResult.Text = $"{(name.Length == 0 ? "You" : name)} is approximately {age} years old.";
    }
}

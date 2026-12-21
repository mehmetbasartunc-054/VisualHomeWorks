namespace Week05_SimpleCalculator;

public class Form1 : Form
{
    private readonly TextBox txtFirst = new() { Name = "txtFirst", Left = 120, Top = 20, Width = 220 };
    private readonly TextBox txtSecond = new() { Name = "txtSecond", Left = 120, Top = 55, Width = 220 };
    private readonly Button btnAdd = new() { Name = "btnAdd", Text = "+", Left = 120, Top = 95, Width = 50 };
    private readonly Button btnSubtract = new() { Name = "btnSubtract", Text = "−", Left = 180, Top = 95, Width = 50 };
    private readonly Button btnMultiply = new() { Name = "btnMultiply", Text = "×", Left = 240, Top = 95, Width = 50 };
    private readonly Button btnDivide = new() { Name = "btnDivide", Text = "÷", Left = 300, Top = 95, Width = 40 };
    private readonly Label lblResult = new() { Name = "lblResult", Left = 120, Top = 140, Width = 240, Text = "" };

    public Form1()
    {
        Text = "Simple Calculator";
        ClientSize = new Size(380, 185);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "First Number:", Left = 20, Top = 24, Width = 95 });
        Controls.Add(new Label { Text = "Second Number:", Left = 20, Top = 59, Width = 95 });
        Controls.Add(new Label { Text = "Result:", Left = 20, Top = 140, Width = 95 });
        Controls.AddRange(new Control[] { txtFirst, txtSecond, btnAdd, btnSubtract, btnMultiply, btnDivide, lblResult });
        btnAdd.Click += (s, e) => Calculate('+');
        btnSubtract.Click += (s, e) => Calculate('-');
        btnMultiply.Click += (s, e) => Calculate('*');
        btnDivide.Click += (s, e) => Calculate('/');
    }

    // One "brain" shared by the four operator buttons.
    private void Calculate(char op)
    {
        if (!double.TryParse(txtFirst.Text, out double a) || !double.TryParse(txtSecond.Text, out double b))
        {
            lblResult.Text = "Please enter two valid numbers.";
            return;
        }
        if (op == '/' && b == 0)
        {
            lblResult.Text = "Cannot divide by zero.";
            return;
        }
        double result = op switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            _ => a / b,
        };
        lblResult.Text = result.ToString("0.########");
    }
}

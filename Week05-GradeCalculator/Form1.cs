namespace Week05_GradeCalculator;

public class Form1 : Form
{
    private readonly TextBox txtName = new() { Name = "txtName", Left = 130, Top = 20, Width = 180 };
    private readonly TextBox txtQuiz = new() { Name = "txtQuiz", Left = 130, Top = 55, Width = 180 };
    private readonly TextBox txtMidterm = new() { Name = "txtMidterm", Left = 130, Top = 90, Width = 180 };
    private readonly TextBox txtFinal = new() { Name = "txtFinal", Left = 130, Top = 125, Width = 180 };
    private readonly Button btnCalculate = new() { Name = "btnCalculate", Text = "Calculate Grade", Left = 130, Top = 160, Width = 180 };
    private readonly Label lblTotal = new() { Name = "lblTotal", Left = 20, Top = 205, Width = 150, Text = "Total: ______" };
    private readonly Label lblGrade = new() { Name = "lblGrade", Left = 180, Top = 205, Width = 150, Text = "Grade: ______" };
    private readonly Label lblMessage = new() { Name = "lblMessage", Left = 20, Top = 235, Width = 320, Height = 35, ForeColor = Color.Firebrick };

    // Max points per component (Quiz 20 + Midterm 30 + Final 50 = 100).
    private const int MaxQuiz = 20, MaxMidterm = 30, MaxFinal = 50;

    public Form1()
    {
        Text = "Student Grade Calculator";
        ClientSize = new Size(360, 285);
        StartPosition = FormStartPosition.CenterScreen;
        string[] labels = { "Student Name:", "Quiz (0-20):", "Midterm (0-30):", "Final (0-50):" };
        for (int i = 0; i < labels.Length; i++)
            Controls.Add(new Label { Text = labels[i], Left = 20, Top = 24 + 35 * i, Width = 105 });
        Controls.AddRange(new Control[] { txtName, txtQuiz, txtMidterm, txtFinal, btnCalculate, lblTotal, lblGrade, lblMessage });
        btnCalculate.Click += btnCalculate_Click;
    }

    private void btnCalculate_Click(object? sender, EventArgs e)
    {
        lblMessage.Text = "";
        if (!TryReadMark(txtQuiz, "Quiz", MaxQuiz, out int quiz) ||
            !TryReadMark(txtMidterm, "Midterm", MaxMidterm, out int midterm) ||
            !TryReadMark(txtFinal, "Final", MaxFinal, out int final))
        {
            lblTotal.Text = "Total: ______";
            lblGrade.Text = "Grade: ______";
            return;
        }
        int total = quiz + midterm + final;
        lblTotal.Text = $"Total: {total}";
        lblGrade.Text = $"Grade: {GetGrade(total)}";
    }

    private bool TryReadMark(TextBox box, string field, int max, out int value)
    {
        if (!int.TryParse(box.Text, out value))
        {
            lblMessage.Text = $"{field}: please enter a whole number.";
            box.Focus();
            return false;
        }
        if (value < 0 || value > max)
        {
            lblMessage.Text = $"{field}: value must be between 0 and {max}.";
            box.Focus();
            return false;
        }
        return true;
    }

    private static string GetGrade(int total)
    {
        if (total >= 90) return "A";
        else if (total >= 80) return "B";
        else if (total >= 70) return "C";
        else if (total >= 60) return "D";
        else return "F";
    }
}

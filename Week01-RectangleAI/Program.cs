// Week 01 - AI Activity (Prompt / Explain / Modify / Test)
// Rectangle: area, perimeter and the diagonal (Part 3), with invalid-input handling (Part 4).
using System.Globalization;

double ReadPositive(string label)
{
    while (true)
    {
        Console.Write($"Enter {label}: ");
        string? text = Console.ReadLine();
        // TryParse: no crash on "abc"; also reject zero/negative values.
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) && value > 0)
            return value;
        Console.WriteLine("Invalid input. Please enter a number greater than 0.");
    }
}

double width = ReadPositive("width");
double height = ReadPositive("height");

double area = width * height;
double perimeter = 2 * (width + height);
double diagonal = Math.Sqrt(width * width + height * height);   // Part 3: modification

Console.WriteLine($"Area      : {area:F2}");
Console.WriteLine($"Perimeter : {perimeter:F2}");
Console.WriteLine($"Diagonal  : {diagonal:F2}");

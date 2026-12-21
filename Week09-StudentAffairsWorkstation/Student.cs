namespace Week09_StudentAffairsWorkstation;

public class Student
{
    public string Name { get; set; } = "";
    public string Dept { get; set; } = "";
    public decimal Gpa { get; set; }
    public int Level { get; set; } = 1;
    public DateTime Enrolled { get; set; } = DateTime.Today;
    public string Email { get; set; } = "";
    public string Notes { get; set; } = "";
}

/// <summary>CSV helpers (quotes, commas and line breaks inside fields survive the round trip - A3).</summary>
public static class Csv
{
    public const string Header = "Name,Dept,Gpa,Level,Enrolled,Email,Notes";

    public static string Escape(string s) =>
        s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

    public static string ToLine(Student s) => string.Join(",",
        Escape(s.Name), Escape(s.Dept),
        s.Gpa.ToString(System.Globalization.CultureInfo.InvariantCulture),
        s.Level, s.Enrolled.ToString("yyyy-MM-dd"), Escape(s.Email), Escape(s.Notes.Replace("\r\n", "\\n").Replace("\n", "\\n")));

    public static List<string> Split(string line)
    {
        var fields = new List<string>();
        var sb = new System.Text.StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                else if (c == '"') inQuotes = false;
                else sb.Append(c);
            }
            else if (c == '"') inQuotes = true;
            else if (c == ',') { fields.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(c);
        }
        fields.Add(sb.ToString());
        return fields;
    }

    /// <summary>Returns null when the line is invalid.</summary>
    public static Student? Parse(string line)
    {
        var f = Split(line);
        if (f.Count < 7) return null;
        if (!decimal.TryParse(f[2], System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal gpa) || gpa < 0 || gpa > 4) return null;
        if (!int.TryParse(f[3], out int level) || level < 1 || level > 6) return null;
        if (!DateTime.TryParse(f[4], System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime enrolled)) return null;
        if (f[0].Trim() == "") return null;
        return new Student { Name = f[0], Dept = f[1], Gpa = gpa, Level = level, Enrolled = enrolled, Email = f[5], Notes = f[6].Replace("\\n", Environment.NewLine) };
    }
}

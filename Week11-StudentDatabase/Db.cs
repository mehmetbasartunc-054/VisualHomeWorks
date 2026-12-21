using Microsoft.Data.Sqlite;

namespace Week11_StudentDatabase;

public record Student(int Id, string FullName, string Department, decimal Gpa);

/// <summary>Data layer. Every statement is parameterized: zero string concatenation of user input.</summary>
public static class Db
{
    // StudentManagement.db sits next to the .exe, so DB Browser for SQLite can open the same file.
    public static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "StudentManagement.db");
    private static string ConnectionString => $"Data Source={DbPath}";

    public static void Initialize()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Students (
                              Id INTEGER PRIMARY KEY,
                              FullName TEXT NOT NULL,
                              Department TEXT NOT NULL,
                              GPA REAL NOT NULL CHECK (GPA >= 0 AND GPA <= 4));";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "SELECT COUNT(*) FROM Students;";
        long count = (long)cmd.ExecuteScalar()!;
        if (count == 0)
        {
            (int, string, string, double)[] seed =
            {
                (20250001, "Ayse Yilmaz", "Computer Engineering", 3.42),
                (20250002, "Can Demir", "Computer Engineering", 2.87),
                (20250003, "Zeynep Kaya", "Electrical Engineering", 3.05),
            };
            foreach (var s in seed)
                Insert(new Student(s.Item1, s.Item2, s.Item3, (decimal)s.Item4));
        }
    }

    public static List<Student> GetAll(string? search = null)
    {
        var list = new List<Student>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, FullName, Department, GPA FROM Students " +
                          "WHERE @q = '' OR FullName LIKE @like OR Department LIKE @like OR CAST(Id AS TEXT) LIKE @like " +
                          "ORDER BY Id;";
        string q = search?.Trim() ?? "";
        cmd.Parameters.AddWithValue("@q", q);
        cmd.Parameters.AddWithValue("@like", "%" + q + "%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Student(r.GetInt32(0), r.GetString(1), r.GetString(2), Convert.ToDecimal(r.GetDouble(3))));
        return list;
    }

    public static void Insert(Student s)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Students (Id, FullName, Department, GPA) VALUES (@id, @name, @dept, @gpa);";
        Bind(cmd, s);
        cmd.ExecuteNonQuery();
    }

    public static int Update(Student s)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Students SET FullName = @name, Department = @dept, GPA = @gpa WHERE Id = @id;";
        Bind(cmd, s);
        return cmd.ExecuteNonQuery();
    }

    public static int Delete(int id)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Students WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery();
    }

    public static long Count()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Students;";
        return (long)cmd.ExecuteScalar()!;
    }

    private static void Bind(SqliteCommand cmd, Student s)
    {
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.Parameters.AddWithValue("@name", s.FullName);
        cmd.Parameters.AddWithValue("@dept", s.Department);
        cmd.Parameters.AddWithValue("@gpa", (double)s.Gpa);
    }
}

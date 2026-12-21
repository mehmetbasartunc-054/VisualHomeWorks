namespace Week07_LibraryManagement;

/// <summary>Model layer: one borrowed book.</summary>
public class Book
{
    public string Title { get; set; } = "";
    public string Member { get; set; } = "";
    public DateTime BorrowedOn { get; set; }

    /// <summary>Drop-off rule: Fri/Sat/Sun -> +3 days, Mon-Thu -> +2 days.</summary>
    public DateTime DueDate => BorrowedOn.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday or DayOfWeek.Sunday
        ? BorrowedOn.AddDays(3)
        : BorrowedOn.AddDays(2);
}

/// <summary>One shared brain above all forms.</summary>
public static class AppData
{
    public static List<Book> Books { get; } = new();
}

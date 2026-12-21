// Week 13 - Activity 2: four LINQ challenges (sort, search, aggregate, group)
var students = new List<Student>
{
    new("Sara", "CE", 92), new("Layla", "EE", 88), new("Ahmed", "CS", 85),
    new("Yusuf", "CE", 79), new("Omar", "CS", 74), new("Mina", "EE", 55),
};

// Challenge 1 - Sorting: rank by grade desc, ties by name.
Console.WriteLine("1) Ranking");
int rank = 1;
foreach (var s in students.OrderByDescending(s => s.Grade).ThenBy(s => s.Name))
    Console.WriteLine($"  {rank++}. {s.Name,-6} {s.Dept} {s.Grade}");

// Challenge 2 - Searching: first >= 90, any failing, all passing (guard null).
var top = students.FirstOrDefault(s => s.Grade >= 90);
Console.WriteLine($"2) Top student: {(top is null ? "nobody" : top.Name)}");
Console.WriteLine($"   Any fail (<60)? {students.Any(s => s.Grade < 60)}");
Console.WriteLine($"   All pass (>=60)? {students.All(s => s.Grade >= 60)}");

// Challenge 3 - Aggregation.
Console.WriteLine($"3) Count={students.Count()} Sum={students.Sum(s => s.Grade)} " +
                  $"Avg={students.Average(s => s.Grade):F1} Max={students.Max(s => s.Grade)} CS={students.Count(s => s.Dept == "CS")}");

// Challenge 4 - Grouping per department.
Console.WriteLine("4) Per department");
foreach (var g in students.GroupBy(s => s.Dept)
                          .Select(g => new { Dept = g.Key, Count = g.Count(), Avg = g.Average(s => s.Grade) })
                          .OrderBy(x => x.Dept))
    Console.WriteLine($"  {g.Dept}: {g.Count} students, average {g.Avg:F1}");

record Student(string Name, string Dept, int Grade);

// Week 03 - Lab: Build a Student Register (abstract class, property validation, delegate + event, struct)
var ali = new Student("Ali", new CourseCode("CPE317", 4));
var ayse = new Student("Ayse", new CourseCode("CPE323", 3));

// Subscribe: Main() subscribes to each student's event.
ali.OnMarkAdded += msg => Console.WriteLine("[event] " + msg);
ayse.OnMarkAdded += msg => Console.WriteLine("[event] " + msg);

ali.AddMark(85);
ali.AddMark(130);   // rejected: outside 0-100, event must NOT fire
ayse.AddMark(72);

Person[] people = { ali, ayse };
foreach (Person p in people) p.Describe();

/// <summary>Delegate for notifications raised when a valid mark is added.</summary>
public delegate void MarkHandler(string msg);

/// <summary>Stretch: a value type holding a course code and its credits.</summary>
public struct CourseCode
{
    /// <summary>Course code, e.g. CPE317.</summary>
    public string Code { get; }
    /// <summary>Credit value.</summary>
    public int Credits { get; }
    /// <summary>Creates a course code.</summary>
    public CourseCode(string code, int credits) { Code = code; Credits = credits; }
    /// <inheritdoc/>
    public override string ToString() => $"{Code} ({Credits} cr)";
}

/// <summary>Abstract base class; cannot be instantiated.</summary>
public abstract class Person
{
    /// <summary>Visible to derived classes only.</summary>
    protected string name;
    /// <summary>Initializes the name.</summary>
    protected Person(string name) { this.name = name; }
    /// <summary>Prints a description of the person.</summary>
    public abstract void Describe();
}

/// <summary>A student with a validated mark.</summary>
public class Student : Person
{
    private int mark;

    /// <summary>Raised exactly once per valid mark.</summary>
    public event MarkHandler? OnMarkAdded;

    /// <summary>Course taken by the student.</summary>
    public CourseCode Course { get; }

    /// <summary>Mark 0-100; setter rejects other values.</summary>
    public int Mark
    {
        get => mark;
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine($"{name}: mark {value} rejected (must be 0-100).");
                return;
            }
            mark = value;
        }
    }

    /// <summary>Calls the base constructor.</summary>
    public Student(string name, CourseCode course) : base(name) { Course = course; }

    /// <summary>Sets the mark and fires the event if the mark was accepted.</summary>
    public void AddMark(int value)
    {
        bool valid = value >= 0 && value <= 100;
        Mark = value;
        if (valid) OnMarkAdded?.Invoke($"{name} received mark {value}");
    }

    /// <summary>Overrides (not hides) the abstract method.</summary>
    public override void Describe() => Console.WriteLine($"Student {name} | {Course} | mark = {Mark}");
}

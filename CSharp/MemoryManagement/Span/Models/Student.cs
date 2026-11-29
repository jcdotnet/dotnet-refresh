namespace Span.Models;

public class Student
{
    public required string Name { get; set; }
    public Memory<int> Scores { get; set; }
}

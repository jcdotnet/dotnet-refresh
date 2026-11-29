namespace Records.Demos;

// Positional record class (the compiler generates init-only properties from the primary constructor params)
public record class Employee(int Id, string Name, string Position); // record class

// Non-positional record class (properties are explicitly declared inside the record body)
public record class Person
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public int Age { get; init; }
}

// Positional record struct
public record struct Point(int X, int Y);

// Non-positional record struct with mutable properties
public record struct Coordinate
{
    public int X { get; set; }
    public int Y { get; set; }
}

// Record struct with init-only and mutable properties
public record struct CoordinateWithInitProperty
{
    public int X { get; init; }
    public int Y { get; init; }
    public string Label { get; set; }
}

// Positional Read-only record struct
public readonly record struct ReadOnlyPoint(int X, int Y);

// Non-positional Read-only record struct
public readonly record struct ReadOnlyCoordinate
{
    // public int X { get; set; }   // Compiler Error: set accessor modifies state

    public int X { get; init; }
    public int Y { get; init; }
}

// Positional record struct with property initialization
public record struct Order(int Id, decimal Amount)
{
    public string Status { get; set; } = "Pending";
}

// Non-positional record struct with property initialization
public record struct Product
{
    public string Name { get; set; } = "Unknown";
    public decimal Price { get; set; }

    // Since record structs are structs, an explicit instance constructor is required
    // when property initializers are used and no primary constructor is declared (CS8983)
    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

public record EmployeeWithSkills(int Id, string Name, List<string> Skills);

public record EmployeeWithSkillsCopy(int Id, string Name, List<string> Skills)
{
    // Custom copy constructor
    protected EmployeeWithSkillsCopy(EmployeeWithSkillsCopy original)
    {
        Id = original.Id;
        Name = original.Name;
        Skills = [.. original.Skills];
    }
}

public record Shape(int X, int Y);
public record NamedShape(string Name, int X, int Y) : Shape(X, Y);

// Computed property initialized only once
public record Rectangle(double Width, double Height)
{
    public double Area { get; } = Width * Height;
}

// Computed property evaluated whenever it is accessed
public record RectangleWithComputedArea(double Width, double Height)
{
    public double Area => Width * Height;
}
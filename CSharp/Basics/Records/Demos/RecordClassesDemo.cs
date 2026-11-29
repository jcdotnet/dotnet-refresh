namespace Records.Demos;

public class RecordClassesDemo
{
    public static void RunDemos()
    {
        // Record classes:
        // They are classes (reference types) designed primarily for representing data.
        // Declared using record of record class (both are equivalent)
        // 
        // Unlike regular classes, they provide built-in value-based equality,
        // meaning that two record instances are considered equal when their data is equal
        //
        // The compiler automatically generates useful members such as Equals(),
        // GetHashCode(), and ToString()
        //
        // Initialization
        var employee = new Employee(1, "John Doe", "Developer");
        var person = new Person()
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30
        };

        // Accessing and displaying properties
        Console.WriteLine(employee.Name);
        Console.WriteLine($"{person.FirstName} {person.LastName}");

        var employee2 = new Employee(1, "John Doe", "Developer");

        Console.WriteLine(employee == employee2); // True
        Console.WriteLine(employee.Equals(employee2)); // True 

        Console.WriteLine(ReferenceEquals(employee, employee2)); // False

        var employee3 = new Employee(1, "John Doe", "Architect");

        Console.WriteLine(employee == employee3); // False

        var person2 = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30
        };

        Console.WriteLine(person == person2); // True

        // Inheritance in record classes
        Shape shape1 = new NamedShape("Rectangle", 10, 20);

        var shape2 = shape1 with { X = 30 };

        Console.WriteLine(shape1);
        Console.WriteLine(shape2);

        Console.WriteLine(shape2 is NamedShape); // True

        Console.WriteLine(shape1 == shape2); // False
    }
}
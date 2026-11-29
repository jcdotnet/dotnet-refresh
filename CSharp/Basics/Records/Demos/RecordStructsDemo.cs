namespace Records.Demos;

public class RecordStructsDemo
{
    public static void RunDemos()
    {
        // Record structs:
        // They are classes (reference types) declared using a special record syntax,
        // designed primarily for storing data rather than behavior.

        // Like record classes, record structs provide built-in value-based equality.
        // The compiler automatically generates the == and != operators,
        // as well as useful members such as Equals(), GetHashCode(), and ToString().
        RecordStructsBasics();
        ReadOnlyRecordStructDemo();
        ExplicitConstructorsDemo();
    }

    public static void RecordStructsBasics()
    {
        // Initialization
        var point = new Point(10, 20);

        var coordinate = new Coordinate()
        {
            X = 10,
            Y = 20
        };

        // Accessing and displaying properties
        Console.WriteLine(point.X);
        Console.WriteLine($"{coordinate.X}, {coordinate.Y}");

        var point2 = new Point(10, 20);

        // Value-based equality
        Console.WriteLine(point == point2); // True
        Console.WriteLine(point.Equals(point2)); // True

        // Immutable properties:
        // The init accessor can also be used in regular record structs
        // to make individual properties immutable after initialization
        var coordinate2 = new CoordinateWithInitProperty()
        {
            X = 10,
            Y = 20,
            Label = "Label"
        };

        // immutableCoordinate.X = 20; // Compiler error (immutable property)
        coordinate2.Label = "New Label";
        Console.WriteLine(coordinate2);

        var order = new Order(1, 99.99m);
        var product = new Product("Laptop", 1200m);

        Console.WriteLine(order);
        Console.WriteLine(product);
    }

    public static void ReadOnlyRecordStructDemo()
    {
        // Readonly record structs:
        // Immutable value types designed primarily to represent data.
        //
        // They combine the features of record structs with the readonly modifier.
        // Their properties are init-only, so their values can be assigned
        // during initialization but cannot be modified afterwards.

        var point = new ReadOnlyPoint(10, 20);

        Console.WriteLine($"{point.X}, {point.Y}");

        // point.X = 30; // Compile-time error

    }

    public static void ExplicitConstructorsDemo()
    {
        // Explicit constructors:
        // Declared manually to control how records are initialized.
        //
        // When do we use them?
        // - To validate constructor arguments.
        // - To enforce required data and initialization rules.
        // - To execute custom initialization logic.

    }
}
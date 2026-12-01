namespace Structs.Demos;

public class StructFeaturesDemo
{
    public struct Category
    {
        // Auto-implemented properties:
        // The compiler generates a hidden backing field to store each property's value.
        public int Id { get; set; }

        public string Name { get; set; }
    }

    #pragma warning disable IDE0290
    public readonly struct CategoryWithCtor
    {
        private readonly int _id;
        private readonly string? _name;

        // Parameterized constructor
        // We can also use primary constructors in structs (see struct below)
        public CategoryWithCtor(int id)
        {
            _id = id;
            // Prior to C#11: compile-time error because not all instance fields
            // were initialized before the constructor finished

            // Since C#11: _name is automatically initialized to its default value (null)
            // We only need to assign it explicitly if we want a different value,
        }
        public override string ToString()
        {
            return $"{_id} - {_name}";
        }

    }
    #pragma warning restore IDE0290

    public readonly struct CategoryWithPrimaryCtor(int id)
    {
        private readonly int _id = id;
        private readonly string? _name;

        public override string ToString()
        {
            return $"{_id} - {_name}";
        }
    }

    public readonly struct ReadOnlyCategory(int id, string name)
    {
        public int Id { get; } = id;
        public string Name { get; } = name;

        public override string ToString()
        {
            return $"{Id} - {Name}";
        }
    }

    public static void RunDemos()
    {
        // Auto-implemented properties
        var category = new Category
        {
            Id = 1,
            Name = "C#"
        };

        Console.WriteLine($"{category.Id} - {category.Name}");

        // Parameterized constructor (C# 11)
        var categoryWithCtor = new CategoryWithCtor(2);

        // Primary constructor (C# 12)
        var categoryWithPrimaryCtor = new CategoryWithPrimaryCtor(3);

        // Readonly struct (Its state cannot be modified after initialization)
        var readonlyCategory = new ReadOnlyCategory(4, "C#");

        // readonlyCategory.Name = "Java"; // Compile-time error

        // This would cause a compile-time error:
        //readonlyCategory = new ReadOnlyCategory(5, "Java");

        Console.WriteLine(categoryWithCtor); // 2 -  
        Console.WriteLine(categoryWithPrimaryCtor); // 3- 
        Console.WriteLine(readonlyCategory); // 4 - C#
    }
}

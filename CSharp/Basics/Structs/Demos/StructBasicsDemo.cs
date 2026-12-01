namespace Structs.Demos;

public class StructBasicsDemo
{
    public struct Category // : ValueType (Structs derive from System.ValueType)
    {
        public int Id;
        public string Name;
    }

    public static void RunDemos()
    {
        // Initialization (we are not creating an object)
        var category = new Category 
        {
            Id = 1,
            Name = "C#"
        };

        Console.WriteLine(category.Id);
        Console.WriteLine(category.Name);

        // Copy by value
        var categoryCopy = category;

        categoryCopy.Id = 2;

        Console.WriteLine($"Original: {category.Id}"); // 1 (struct: value type)
        Console.WriteLine($"Copy: {categoryCopy.Id}");

        // Default initialization
        var defaultCategory = default(Category);

        Console.WriteLine(defaultCategory.Id); // 0
        Console.WriteLine(defaultCategory.Name is null); // True

        // default(ClassName) returns null, whereas default(StructName)
        // returns an instance with all fields set to their default values.
    }
}

namespace Structs.Demos;

public class StructConstructorsDemo
{
    #pragma warning disable IDE0290
    public struct Category
    {
        public int Id;
        public string Name;

        // Parameterized constructor
        // We can use primary constructors in structs (see struct below)
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public struct CategoryWithPrimaryCtor(int id, string name)
        {
            public int Id = id;
            public string Name = name;
        }
    }
    #pragma warning restore IDE0290

    public static void RunDemos()
    {
        // Parameterized constructor
        var category1 = new Category(1, "C#");

        // Default initialization
        var category2 = new Category(); // Structs: no compile-time error

        // A struct always supports default initialization,
        // even when a parameterized constructor is declared.
        // In a class, declaring a parameterized constructor prevents the
        // compiler from generating the default parameterless constructor

        Console.WriteLine($"{category1.Id} - {category1.Name}");
        Console.WriteLine($"{category2.Id} - {category2.Name}");
    }

}

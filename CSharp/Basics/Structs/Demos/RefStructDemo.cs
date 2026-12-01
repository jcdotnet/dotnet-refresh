using System.Security.Cryptography;
using System.Xml.Linq;

namespace Structs.Demos;

public class RefStructDemo
{
    public ref struct Category
    {
        public int Id;
        public string Name;
    }
    public ref struct Buffer
    {
        public int Value;
    }
    public struct CategoryRegularStruct
    {
        public int Id;
        public string Name;

        public override readonly string ToString() => $"{Id} - {Name}";
    }

    public class Blog
    {
        public CategoryRegularStruct Category; 
        // public Category Category; // Ref struct: compile-time error
    }

    public static void RunDemos()
    {
        var category = new Category
        {
            Id = 1,
            Name = "C#"
        };

        Console.WriteLine($"{category.Id} - {category.Name}");

        var buffer = new Buffer
        {
            Value = 10
        };

        Console.WriteLine(buffer.Value);

        // Ref struct: boxing is not allowed.
        // object obj1 = buffer; // Compile-time error
        // object obj2 = buffer; // Compile-time error

        var cat = new CategoryRegularStruct();
        object obj3 = cat;
        Console.WriteLine(obj3.GetType());

        // Arrays
        var categories = new CategoryRegularStruct[2];
        var csharp = new CategoryRegularStruct
        {
            Id = 1,
            Name = "C#"
        };

        categories[0] = csharp;
        Console.WriteLine(categories[0]);
        Console.WriteLine(categories[1]);

        // var categories = new Category[2]; // Compile-time error
        // var buffers = new Buffer[2];      // Compile-time error

        // Generics
        var categoryList = new List<CategoryRegularStruct>
        {
            csharp
        };
        Console.WriteLine(categoryList.First());
        // var bufferList = new List<Buffer>();  // Compile-time error
    }
}

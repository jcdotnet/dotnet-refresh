using static System.Net.Mime.MediaTypeNames;

namespace Strings.Demos;

public class StringDemo
{
    public static void StringImmutabilityDemo()
    {
        string hello1 = "Hello, World";
        string hello2 = hello1;

        // Strings are immutable, so the original string cannot be modified
        // Reassigning hello1 makes it refer to a different string object
        hello1 = "Hello, Beautiful World!";

        // hello2 still refers to the original string
        Console.WriteLine(hello2);

        // Hello, World!
        // Therefore, hello1 and hello2 will refer to different memory locations

        string hello3 = hello1;             // hello1 and hello3 refers to the same memory location
        hello2 = hello3;                    // hello2 and hello3 now refer to the same string object

        Console.WriteLine($"{hello1} {hello2} {hello3}");

        // Hello, Beautiful World! Hello, Beautiful World! Hello, Beautiful World!

        string hello = "Hello, World";

        // Strings are immutable, so ToUpper() returns a new string instead of modifying the original
        string upper = hello.ToUpper();

        Console.WriteLine(hello); // Hello, World
        Console.WriteLine(upper); // HELLO, WORLD
    }

    public static void StringManipulationDemo()
    {
        string hello = "Hello, Beautiful World!";

        // String immutability: These methods return new strings

        Console.WriteLine(hello.ToUpper());
        Console.WriteLine(hello.ToLower());

        // Substrings and slices
        #pragma warning disable
        Console.WriteLine(hello.Substring(0, 5));       // Hello
        Console.WriteLine(hello.Substring(7));          // Beautiful World! 
        Console.WriteLine(hello.Substring(7, 9));       // Beautiful
        #pragma warning restore

        // Indices and Ranges (C# 8.0)
        Console.WriteLine(hello[..5]);       // Hello
        Console.WriteLine(hello[7..]);       // Beautiful World!
        Console.WriteLine(hello[7..16]);     // Beautiful

        Console.WriteLine(hello.Replace('H', 'B'));             // Bello, Beautiful World!
        Console.WriteLine(hello.Replace('o', 'x'));             // Hellx, Beautiful Wxrld!
        Console.WriteLine(hello.Replace("Beautiful", "My"));    // Hello, My World!

        Console.WriteLine(hello.Insert(7, "Super"));                            // Hello, SuperBeautiful World!
        Console.WriteLine(hello.Insert(hello.IndexOf("Beautiful"), "Super"));   // Hello, SuperBeautiful World!
        Console.WriteLine(hello.Remove(7, 10));                                 // Hello, World!

        // Original string has not changed
        Console.WriteLine(hello);           // "Hello, Beautiful World!"
    }

    public static void SplittingAndJoiningDemo()
    {
        string hello = "Hello, Beautiful World!";

        var words = hello.Split(' ');
        foreach (var word in words) Console.WriteLine(word);    // Hello, // Beautiful // World!

        Console.WriteLine(string.Join('-', words));             // Hello,-Beautiful-World!

        foreach (var word in words)
            Console.WriteLine(word.TrimEnd(','));               // Hello, // Beautiful World!

        words = hello.Split(',');
        foreach (var word in words) Console.WriteLine(word);    // Hello  //  Beautiful World!
        foreach (var word in words)
            Console.WriteLine(word.TrimStart());                // Hello  // Beautiful World!

        var chars = hello.ToCharArray();
        foreach (var c in chars) Console.WriteLine(c);

        string text = "Hello,, Beautiful World!";

        // Splitting using multiple separators and remove empty entries
        words = text.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine(string.Join(' ', words));             // Hello Beautiful World!
    }

    public static void ComparisonAndSearchingDemo()
    {
        string hello = "Hello, Beautiful World!";
        string hello2 = "Hello, Beautiful World!";

        Console.WriteLine(hello == hello2);                     // True
        Console.WriteLine(hello.Equals(hello2));                // True
        // Case-insensitive comparison
        Console.WriteLine(hello.Equals("hello, beautiful world!", StringComparison.OrdinalIgnoreCase)); // True
        
        // StartsWith() and EndsWith()
        Console.WriteLine(hello.StartsWith('H'));               // True
        Console.WriteLine(hello.StartsWith("Hello"));           // True
        Console.WriteLine(hello.StartsWith(hello2));            // True
        Console.WriteLine(hello.EndsWith("World!"));            // True
        Console.WriteLine(hello.StartsWith("hello", StringComparison.OrdinalIgnoreCase));   // True
        Console.WriteLine(hello.Contains("beautiful", StringComparison.OrdinalIgnoreCase)); // True

        // Contains()
        Console.WriteLine(hello.Contains("Beautiful"));         // True
        Console.WriteLine(hello.Contains(hello2));              // True

        // IndexOf() and LastIndexOf()
        Console.WriteLine(hello.IndexOf("Beautiful"));          // 7
        Console.WriteLine(hello.IndexOf('e'));                  // 1
        Console.WriteLine(hello.IndexOf('z'));                  // -1
        Console.WriteLine(hello.IndexOf('e', 2));               // 8
        Console.WriteLine(hello.LastIndexOf('e'));              // 8
    }

    public static void ValidationAndFormattingDemo()
    {
        // String validation
        string? value = null;

        Console.WriteLine(string.IsNullOrEmpty(value)); // True
        Console.WriteLine(string.IsNullOrEmpty(""));    // True
        Console.WriteLine(string.IsNullOrEmpty(" "));   // False

        Console.WriteLine(string.IsNullOrWhiteSpace(" ")); // True

        // String formatting and interpolation
        string city = "Málaga";
        string country = "Spain";

        Console.WriteLine(string.Format("{0} is a city in {1}.", city, country));
        Console.WriteLine($"{city} is a city in {country}.");
    }

    public static void StringLinqDemo()
    {
        string hello = "Hello, World!"; 

        char[] vowels = ['A', 'a', 'E', 'e', 'I', 'i', 'O', 'o', 'U', 'u'];

        // Vowels count Using a for loop
        int vowelsCount = 0;

        for (int i = 0; i < hello.Length; i++)
        {
            if (Array.IndexOf(vowels, hello[i]) != -1)
                vowelsCount++;
        }

        Console.WriteLine(vowelsCount); // 3

        // Vowels count using LINQ
        Console.WriteLine(hello.Count(ch => true));                             // 13
        Console.WriteLine(hello.Count(ch => Array.IndexOf(vowels, ch) != -1));  // 3
        Console.WriteLine(hello.Count(ch => vowels.Contains(ch)));              // 3
        Console.WriteLine([.. hello.Where(ch => vowels.Contains(ch))]);         // eoo
    }
}
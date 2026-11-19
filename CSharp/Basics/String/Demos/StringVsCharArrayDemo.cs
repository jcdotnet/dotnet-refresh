namespace Strings.Demos;

public class StringVsCharArrayDemo
{
    public static void RunDemo()
    {
        // Mutability
        string text = "Hello";
        char[] characters = text.ToCharArray();

        characters[0] = 'Y'; // string is immutable, whereas char[] is mutable

        Console.WriteLine(text);                    // Hello
        Console.WriteLine(new string(characters));  // Yello

        // text[0] = 'Y'; // Compile-time error: string indexer is read-only.

        // Length
        string emoji = "😀"; // two chars // a single Unicode scalar value

        Console.WriteLine($"Length: {emoji.Length}"); // 2
        Console.WriteLine($"Length: {emoji.ToCharArray().Length}"); // 2

        string hello = "hello😀"; // 7 chars // 6 Unicode scalar values

        Console.WriteLine($"Length: {hello.Length}"); // 7

        // Unicode representation

        // A char represents a 16-bit UTF-16 code unit.
        // Some Unicode characters require two char values (surrogate pairs)

        // EnumerateRunes() iterates over the Unicode scalar values (Runes) in a string
        Console.WriteLine(emoji.EnumerateRunes().Count()); // 1
        Console.WriteLine(hello.EnumerateRunes().Count()); // 6
    }
}

using Span.Helpers;

namespace Span.Demos;

public class ReadOnlySpanDemo
{
    public static void RunDemos()
    {
        string hello = "Hello, World!";

        // Creating a read-only span (view, NOT copy)
        ReadOnlySpan<char> span = hello.AsSpan();

        Console.WriteLine(span[0]); // H
        Console.WriteLine(span[7]); // W

        // Creating a slice
        ReadOnlySpan<char> slice = span[..5]; // short for span.Slice(0,5)

        foreach (char character in slice)
        {
            Console.Write(character); // Hello
        }
        Console.WriteLine();

        // Practical example: parsing a string without creating substrings
        string command = "1002:7";

        ReadOnlySpan<char> text = command.AsSpan();

        int separator = text.IndexOf(':');

        if (int.TryParse(text[..separator], out int orderId))
        {
            Console.WriteLine(orderId); // 1002
        }

        if (int.TryParse(text[(separator + 1)..], out int quantity))
        {
            Console.WriteLine(quantity); // 7
        }

        // Comparing: Getting the same values using Substring() (creates new strings)
        // Even VS says: prefer 'AsSpan' over 'Substring' when span-based overloads are available
        string orderIdText = command[..separator]; // command.Substring(0, separator);
        string quantityText = command[(separator + 1)..]; //  command.Substring(separator + 1);

        if (int.TryParse(command.Substring(0, separator), out int orderId2))
        {
            Console.WriteLine(orderId2); // 1002
        }

        if (int.TryParse(command.Substring(separator + 1), out int quantity2))
        {
            Console.WriteLine(quantity2); // 7
        }

        // Span<T> and ReadOnlySpan<T> are ref structs with lifetime restrictions

        // DON'T: Store a ReadOnlySpan<T> in an ordinary class field
        // private ReadOnlySpan<char> text;

        // DON'T: Capture a ReadOnlySpan<T> in a lambda
        // ReadOnlySpan<char> text = "Hello";
        // Func<int> getLength = () => text.Length;

        // Extension methods (requires explicit conversion to Span)
        if (!command.AsSpan().ContainsColon())
        {
            Console.WriteLine();
        }

        // Since C# 14: The compiler applies the implicit conversion automatically
        if (!command.ContainsColon())
        {
            Console.WriteLine("");
        }
    }
}
using Span.Helpers;

namespace Span.Demos;

public class SpanDemo
{
    public static void RunDemos()
    {
        int[] numbers = [10, 20, 30, 40, 50];

        // Assigning an array to another variable (reference, NOT copy)
        int[] numbers2 = numbers;

        Console.WriteLine(numbers2.Length); // 5 (always the full array)

        // Creating a span (view, NOT copy)
        Span<int> span = numbers;

        Console.WriteLine(span[0]); // 10
        Console.WriteLine(span[2]); // 30

        span[0] = 100;

        Console.WriteLine(span[0]); // 100
        Console.WriteLine(numbers[0]); // 100

        // Creating a slice from the span
        Span<int> slice = span.Slice(1, 3);

        foreach (int number in slice)
        {
            Console.WriteLine(number); // Outputs: 20, 30, 40
        }

        // Comparing: Getting the same elements using an array (it creates a copy)
        int[] subset = numbers2[1..4];

        foreach (int number in subset)
        {
            Console.WriteLine(number); // Outputs: 20, 30, 40
        }
        // Creates a new array, requiring additional memory allocation and more GC work

        slice[0] = 200;

        Console.WriteLine(numbers[1]); // 200

        // Processing a portion of an array without creating a new array
        int sum = 0;

        foreach (int value in slice)
        {
            sum += value;
        }

        Console.WriteLine(sum); // 270

        // Span<T> and ReadOnlySpan<T> are ref structs with lifetime restrictions

        // DON'T: Store a Span<T> in an ordinary class field
        // private Span<char> text;

        // DON'T: Capture a ReadOnlySpan<T> in a lambda
        // Span<char> text = "Hello";
        // Func<int> getLength = () => text.Length;

        // Generic methods accepting Span<T> or ReadOnlySpan<T>
        Console.WriteLine(SpanHelpers.HasItems<int>(numbers));

        // Since C#14 the compiler can infer the generic type argument
        Console.WriteLine(SpanHelpers.HasItems(numbers));

    }
}

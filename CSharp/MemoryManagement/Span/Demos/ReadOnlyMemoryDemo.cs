namespace Span.Demos;

public class ReadOnlyMemoryDemo
{
    public static void RunDemos()
    {
        int[] numbers = [10, 20, 30, 40, 50];

        // Creating a ReadOnlyMemory<T> (read-only view, NOT copy)
        ReadOnlyMemory<int> memory = numbers;

        Console.WriteLine(memory.Length); // 5
        Console.WriteLine(memory.Span[0]); // 10

        // Creating a slice
        ReadOnlyMemory<int> slice = memory.Slice(1, 3);

        foreach (int number in slice.Span)
        {
            Console.WriteLine(number); // Outputs: 20, 30, 40
        }

        // Trying to modify through ReadOnlyMemory<T> (not allowed)
        //slice.Span[0] = 200; // Compile-time error

        // Modifying the original array
        numbers[1] = 200;

        Console.WriteLine(slice.Span[0]); // 200
    }
}

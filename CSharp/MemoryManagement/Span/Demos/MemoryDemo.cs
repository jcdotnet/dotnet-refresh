using Span.Models;

namespace Span.Demos;

public class MemoryDemo
{
    public static async Task RunDemos()
    {
        int[] numbers = [10, 20, 30, 40, 50];

        // Creating a Memory<T> (view, NOT copy)
        Memory<int> memory = numbers;

        Console.WriteLine(memory.Length);   // 5
        Console.WriteLine(memory.Span[0]);  // 10

        // Creating a slice
        Memory<int> slice = memory.Slice(1, 3);

        foreach (int number in slice.Span)
        {
            Console.WriteLine(number);      // Outputs: 20, 30, 40
        }

        // Modifying elements
        slice.Span[0] = 200;

        Console.WriteLine(numbers[1]); // 200

        // Memory<T> is a struct, NOT a ref struct
        // It does not have the same lifetime restrictions as Span<T>

        // ALLOWED: Store Memory<T> in class fields or properties
        Student student = new()
        {
            Name = "John",
            Scores = memory // private Memory<int> scores
        };

        Console.WriteLine(student.Scores.Span[0]); // 100

        // ALLOWED: Use Memory<T> in an async method
        static async Task ProcessAsync(Memory<int> memory)
        {
            await Task.Delay(100);
            memory.Span[0] = 100;
        }

        await ProcessAsync(slice);
    }
}

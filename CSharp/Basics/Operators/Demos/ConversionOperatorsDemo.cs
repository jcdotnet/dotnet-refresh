using Operators.Examples;

namespace Operators.Demos;

public class ConversionOperatorsDemo
{
    public static void RunDemos()
    {
        // Implicit conversion from int to Number
        {
            Number number = 42;

            Console.WriteLine(number);
        }
        // Explicit conversion fom Number to int
        {
            Number number = 42;
            int value = (int)number;

            Console.WriteLine(value);
        }

        // Implicit conversion from Number to int
        {
            Number number = new(42);
            // int value = number; // Compilation error
            int value = (int)number;
        }
    }
}

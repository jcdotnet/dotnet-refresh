using Operators.Examples;

namespace Operators.Demos;

internal class OperatorOverloadingDemo
{
    public static void RunDemos()
    {
        // + overload
        Number a = new(10);
        Number b = new(20);

        Number result = a + b;

        Console.WriteLine($"{a} + {b} = {result}");

        // == & != overload
        Console.WriteLine(a == b);      // False: == operator 
        Console.WriteLine(a.Equals(b)); // False: Equals()

        Number c = new(10);

        Console.WriteLine(a == c);      // True: == operator
        Console.WriteLine(a.Equals(c)); // True: Equals()

        // Since == is overloaded, we cannot use it to check object identity
        Console.WriteLine(ReferenceEquals(a, c)); // False

        // Relational operators
        Console.WriteLine(a < b);  // True
        Console.WriteLine(a > b);  // False
        Console.WriteLine(a <= c); // True
        Console.WriteLine(a >= c); // True

    }
}

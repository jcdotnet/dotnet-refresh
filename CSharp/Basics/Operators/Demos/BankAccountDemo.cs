using Operators.Examples;

namespace Operators.Demos;

public class BankAccountDemo
{
    public static void RunDemos()
    {
        BankAccount acc1 = new(1001, BankAccountType.Checking, 1500m);
        BankAccount acc2 = new(1001, BankAccountType.Checking, 1500m);
        BankAccount acc3 = new(1002, BankAccountType.Checking, 1500m);

        Console.WriteLine(acc1);
        Console.WriteLine(acc2);

        // == and != operators
        Console.WriteLine(acc1 == acc2); // True
        Console.WriteLine(acc1 != acc3); // True

        // Equals()
        Console.WriteLine(acc1.Equals(acc2)); // True

        // Object identity
        Console.WriteLine(ReferenceEquals(acc1, acc2)); // False

        // GetHashCode()
        Console.WriteLine(acc1.GetHashCode() == acc2.GetHashCode()); // True
    }
}

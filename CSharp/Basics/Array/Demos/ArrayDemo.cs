using Classes;

namespace Arrays.Demos;

internal class ArrayDemo
{
    public static void RunDemos()
    {
        SystemArrayMethods();
        MultidimensionalArraysDemo();
        JaggedArraysDemo();
        ArrayCopyDemo();
    }

    public static void SystemArrayMethods()
    {
        // System.Array Properties and Methods
        // https://learn.microsoft.com/en-us/dotnet/api/system.array?view=net-9.0

        double[] doubleArr = [10, 10, 20, 30, 50];
        string[] sArr = ["One", "Two", "Three"];

        Console.WriteLine($"30 is found at index {Array.IndexOf(doubleArr, 30)}"); // 3
        Console.WriteLine($"60 is found at index {Array.IndexOf(doubleArr, 60)}"); // -1 (not found)

        int index = Array.IndexOf(doubleArr, 10, 1); // Starting from index 1 (included)
        Console.WriteLine($"Second ocurrence of 10 is found at index {index}"); // 1

        // BinarySearch (better performance but only works in sorted arrays)
        Console.WriteLine($"30 is found at index {Array.BinarySearch(doubleArr, 30)}"); // 3
        Console.WriteLine($"60 is found at index {Array.BinarySearch(doubleArr, 60)}"); // -6 (not found)

        Array.Clear(doubleArr, 0, doubleArr.Length); // clears all the array

        foreach (var d in doubleArr) { Console.WriteLine(d); } // 0 0 0 0 0 

        // doubleArr = new double[] { 10, 20, 30, 40, 50 };
        doubleArr = [10, 20, 30, 40, 50]; // same (collection expression)

        Array.Clear(doubleArr, 2, 2); // clears 2 elements starting from index 2

        foreach (var d in doubleArr) { Console.WriteLine(d); } // 10 20 0 0 50

        Array.Resize(ref doubleArr, 6);
        foreach (var d in doubleArr) { Console.WriteLine(d); } // 10 20 0 0 50 0

        doubleArr = [10, 0, 30, 20, 50, 40];
        Array.Sort(doubleArr); // ascending order
        foreach (var d in doubleArr) { Console.WriteLine(d); } // 0 10 20 30 40 50
        Array.Sort(sArr); // ascending order
        foreach (var s in sArr) { Console.WriteLine(s); } // One Three Two

        Array.Reverse(sArr); // reverses array
        foreach (var s in sArr) { Console.WriteLine(s); } // Two Three One
    }

    public static void MultidimensionalArraysDemo()
    {
        // Multidimensional arrays (rectangular arrays): all rows have the same number of columns
        // https://www.w3schools.com/cs/cs_arrays_multi.php
        int[,] numbers =
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

        // C# 12 collection expressions ([]) do not support multidimensional arrays ([,])

        Console.WriteLine(numbers[0, 0]); // 1
        Console.WriteLine(numbers[1, 2]); // 6

        Console.WriteLine(numbers.GetLength(0)); // 2 (rows)
        Console.WriteLine(numbers.GetLength(1)); // 3 (columns)
    }

    public static void JaggedArraysDemo()
    {
        // Jagged arrays: each element contains another array (inner arrays can have different lengths)
        int[][] numbers =
        [
            [1, 2],
            [3, 4, 5],
            [6]
        ];

        // C# 12 collection expressions ([]) does support jagged arrays ([][])

        Console.WriteLine(numbers[0][0]); // 1
        Console.WriteLine(numbers[1][2]); // 5
        Console.WriteLine(numbers[2][0]); // 6
    }

    public static void ArrayCopyDemo()
    {
        // array of objects
        Employee employee1 = new() { Id = 1, Name = "John Doe", Position = "Manager", Location = "London" };
        Employee employee2 = new() { Id = 2, Name = "Jane Doe", Position = "Developer", Location = "Madrid" };
        Employee employee3 = new() { Id = 3, Name = "Mike Doe", Position = "Designer", Location = "Málaga" };

        Employee[] employees = [employee1, employee2, employee3];

        foreach (var employee in employees) Console.WriteLine(employee);

        // CopyTo() copies the element references into the destination array (shallow copy)
        // Shallow copy: only references to objects are copied, not the objects themselves.
        // https://learn.microsoft.com/en-us/dotnet/api/system.array.copyto?view=net-9.0

        Employee[] copiedArray = new Employee[3];
        employees.CopyTo(copiedArray, 0);           // start index 0
        //employees.CopyTo(copiedArray, 2);         // System.ArgumentException

        Console.WriteLine(ReferenceEquals(employees[0], copiedArray[0])); // True

        // Clone() creates a new array and copies the element references into it (shallow copy)
        // https://learn.microsoft.com/es-es/dotnet/api/system.array.clone?view=net-9.0

        // Clone() returns object, so we cast it to Employee[]
        var clonedArray = (Employee[])employees.Clone();

        Console.WriteLine(ReferenceEquals(employees[0], clonedArray[0])); // True

        // Deep Copy (creates new object for each element)

        var deepCopy = new Employee[employees.Length];
        for (int i = 0; i < employees.Length; i++)
        {
            deepCopy[i] = (Employee)employees[i].Clone();
        }

        Console.WriteLine(ReferenceEquals(employees[0], deepCopy[0])); // False

        // Modifying the original employee
        employees[0].Position = "Developer";

        Console.WriteLine("Copied Array:");
        foreach (var employee in copiedArray) Console.WriteLine(employee);  // John position is Developer

        Console.WriteLine("Cloned Array:");
        foreach (var employee in clonedArray) Console.WriteLine(employee);  // John position is Developer

        Console.WriteLine("Deep Copied Array:");
        foreach (var employee in deepCopy) Console.WriteLine(employee);     // John position is Manager
    }
}
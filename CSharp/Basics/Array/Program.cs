using Arrays.Demos;

// Arrays (= reference type = multiple variables of the same type)
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/arrays

Console.WriteLine("Arrays");

// Array initialization
// type[] referenceVariableName  = new type[size]
int[] arr = new int[2]; // init array

//int[] emptyArray = new int[0]; // // Initialize an empty array
int[] emptyArray = []; // init empty array using collection expression

// empty arrays (reference to an empty array) != null (no reference to an array)

// Array initialization with values
// int[] intArr = new int[2] { 1, 2 }; // init array and values
// int[] intArr = { 1, 2 };
int[] intArr = [1, 2]; // using collection expression

// string[] sArr = new string[3] { "One", "Two", "Three" }; // init array and values
// string[] sArr = { "One", "Two", "Three" }; // same as above
string[] sArr = ["One", "Two", "Three"]; // using collection expression

// The array variable stores a reference to the array object
// Array elements are stored sequentially in memory, starting at the first element (index 0).
// A pointer to an array points to the memory address of its first element (arr[0])
int[] numbers = [1, 2];
unsafe
{
    fixed (int* p = &numbers[0])
    {
        Console.WriteLine(*p);      // 1
        Console.WriteLine(p[0]);    // 1
        Console.WriteLine(p[1]);    // 2
    }
}

// Accessing array elements (zero-based indexing)
Console.WriteLine(arr[0]); // 0
Console.WriteLine(arr[1]); // 0

// Setting array elements
arr[0] = 1;
arr[1] = 2;
Console.WriteLine(arr[0]); // 1
Console.WriteLine(arr[1]); // 2

// Console.WriteLine(arr[2]); // runtime exception (System.IndexOutOfRangeException)

// Iterating through arrays using for and foreach
for (int i = 0; i < sArr.Length; i++)
{
    Console.WriteLine(sArr[i]);
}

foreach (int i in intArr) {  Console.WriteLine(i); }
foreach (var s in sArr) { Console.WriteLine(s); }

ArrayDemo.RunDemos();
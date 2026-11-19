using Strings.Demos;

// A string is an immutable sequence of UTF-16 characters (char)
// https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/
// https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-9.0

Console.WriteLine("Strings");

// String initialization
String hello1 = "Hello, World!";    // System.String 
string hello2 = "Hello, World!";    // string = keyword for System.String 

Console.WriteLine(hello1);          // Hello, World!
Console.WriteLine(hello1.Length);   // 13
Console.WriteLine(hello2[0]);       // H
Console.WriteLine(hello2[12]);      // !

Console.WriteLine("String immutability");
StringDemo.StringImmutabilityDemo();

Console.WriteLine("String manipulation");
StringDemo.StringManipulationDemo();

Console.WriteLine("Splitting and joining");
StringDemo.SplittingAndJoiningDemo();

Console.WriteLine("String comparison and searching");
StringDemo.ComparisonAndSearchingDemo();

Console.WriteLine("String validation and formatting");
StringDemo.ValidationAndFormattingDemo();

Console.WriteLine("LINQ");
StringDemo.StringLinqDemo();

Console.WriteLine("Comparison with char arrays");
StringVsCharArrayDemo.RunDemo(); 

Console.WriteLine("String Builder");
StringBuilderDemo.RunDemo();

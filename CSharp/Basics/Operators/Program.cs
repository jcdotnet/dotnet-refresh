// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/operator-overloading

using Operators.Demos;

Console.OutputEncoding = System.Text.Encoding.UTF8; // €
Console.WriteLine("Operators");

OperatorOverloadingDemo.RunDemos();
ConversionOperatorsDemo.RunDemos();
LogicalOperatorsDemo.RunDemos();
BankAccountDemo.RunDemos();
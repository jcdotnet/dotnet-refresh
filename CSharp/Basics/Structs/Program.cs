using Structs.Demos;

// Structs
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct
// A struct is a value type. It encapsulates data and related functionality
// Structs do not support inheritance, but they can implement interfaces
Console.WriteLine("Structs");
StructBasicsDemo.RunDemos();
StructConstructorsDemo.RunDemos();
StructFeaturesDemo.RunDemos();

// Ref structs
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/ref-struct
// A ref struct is a value type with additional restrictions
// It cannot be boxed or stored on the managed heap
// It is designed for scenarios involving references to memory
Console.WriteLine("Ref structs");
RefStructDemo.RunDemos();

// Span<T> is a well-known example of a ref struct
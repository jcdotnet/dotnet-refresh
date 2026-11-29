using Span.Demos;

// Span<T> ref struct: A view over existing data
// https://learn.microsoft.com/en-us/dotnet/api/system.span-1
// A span is a view over a contiguous region of memory
// A Span<T> is a type that represents a view over a contiguous region of memory
// The view identifies where the region starts and how many elements it includes
// It provides an efficient way to access and manipulate data without copying it

Console.WriteLine("Span");
SpanDemo.RunDemos();

// ReadOnlySpan<T> ref Struct: A read-only view over a contiguous region of memory
// https://learn.microsoft.com/en-us/dotnet/api/system.readonlyspan-1
Console.WriteLine("ReadOnlySpan");
ReadOnlySpanDemo.RunDemos();

// Memory<T> Struct: A view over a contiguous region of memory
// https://learn.microsoft.com/en-us/dotnet/api/system.memory-1
// Memory<T> is a regular struct, NOT a ref struct
// Unlike Span<T>, it can be stored in class fields and used across await boundaries
Console.WriteLine("Memory");
await MemoryDemo.RunDemos();

// ReadOnlyMemory<T> Struct: A read-only view over a contiguous region of memory
// https://learn.microsoft.com/en-us/dotnet/api/system.readonlymemory-1
Console.WriteLine("ReadOnlyMemory");
ReadOnlyMemoryDemo.RunDemos();
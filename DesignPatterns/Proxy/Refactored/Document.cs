using Proxy.Refactored.Interfaces;

namespace Proxy.Refactored;

public class Document : IDocument
{
    public required string Title { get; set; }
    public string? Content { get; set; }

    public void Display()
    {
        Console.WriteLine($"{Title}:\n{Content}");
    }
}

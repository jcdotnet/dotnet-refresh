namespace Proxy.Original;

public class Document
{
    public required string Title { get; set; }
    public string? Content { get; set; }

    public void Display()
    {
        Console.WriteLine($"{Title}:\n{Content}");
    }
}

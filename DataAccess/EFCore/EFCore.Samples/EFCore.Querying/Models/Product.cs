namespace EFCore.Querying.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    // Overridden for debugging purposes
    // In production, we should avoid using entity models for presentation 
    // A DTO or a dedicated presentation layer is usually more appropriate
    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Price: {Price}, Stock: {Stock}";
    }
}

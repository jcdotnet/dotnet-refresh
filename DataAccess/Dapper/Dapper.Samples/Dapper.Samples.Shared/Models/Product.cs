namespace Dapper.Samples.Shared.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}; Name: {Name}, Description: {Description ?? "N/A"}; Price: {Price}; Stock {Stock}";
    }
}

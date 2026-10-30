namespace SRP.Models;

public class Order
{
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }

    public bool IsValid => !string.IsNullOrWhiteSpace(ProductName);

    public double TotalPrice => Quantity * Price;
}

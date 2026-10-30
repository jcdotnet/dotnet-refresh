namespace SRP.Original;

public class OrderWithoutSRP
{
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }

    public double TotalPrice => Quantity * Price; // expression-bodied getter (C# 7)
    private string GenerateOrder()
    {
        return $"""

        Product Name:   {ProductName} 
        Quantity:       {Quantity}

        Total Price:    {TotalPrice}
        """;
    }

    public void SaveToFile()
    {
        if (string.IsNullOrEmpty(ProductName))
        {
            Console.WriteLine("Please, add a product to the order");
            return;
        }

        using StreamWriter sw = new (ProductName + "_WITHOUT_SRP");
        sw.WriteLine($"Order: {GenerateOrder()}");
    }
}

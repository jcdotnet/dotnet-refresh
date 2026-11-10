namespace LongMethod.Refactored;

public class OrderProcessor
{
    public static void ProcessOrder()
    {
        string customerName = "John Smith";

        var products = new List<(string Name, decimal Price, int Quantity)> // List of tuples
        {
            ("Keyboard", 49.99m, 2),
            ("Mouse", 19.99m, 1),
            ("Monitor", 129.99m, 1)
        };
        var subtotal = CalculateTotal(products);
        var discount = CalculateDiscount(subtotal);
      
        var discountedTotal = subtotal - discount;

        var shippingCost = CalculateShipping(discountedTotal);

        DisplaySummary(customerName, products, subtotal, discount, shippingCost, discountedTotal + shippingCost);
    }

    private static decimal CalculateTotal(List<(string Name, decimal Price, int Quantity)> products)
    {
        var subtotal = 0m;
        foreach (var product in products)
        {
            decimal productTotal = product.Price * product.Quantity;
            subtotal += productTotal;
        }
        return subtotal;
    }

    private static decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal > 100)
        {
            return subtotal * 0.10m;
        }

        return 0m;
    }

    private static decimal CalculateShipping(decimal discountedTotal)
    {

        if (discountedTotal > 150)
        {
            return 0;
        }
        return 5m;
    }

    public static void DisplaySummary(string customerName,
        List<(string Name, decimal Price, int Quantity)> products,
        decimal subtotal, decimal discount, decimal shippingCost, decimal finalTotal)
    {
        Console.WriteLine("===== ORDER SUMMARY =====");
        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine();

        Console.WriteLine("Products:");
        foreach (var product in products)
        {
            decimal productTotal = product.Price * product.Quantity;

            Console.WriteLine(
                $"{product.Name} - {product.Quantity} x {product.Price}€ = {productTotal}€");
        }

        Console.WriteLine();
        Console.WriteLine($"Subtotal: {subtotal}€");
        Console.WriteLine($"Discount: {discount}€");
        Console.WriteLine($"Shipping: {shippingCost}€");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Total: {finalTotal}€");
    }
}

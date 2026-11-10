namespace LongMethod.Original;

public class OrderProcessor
{
    public static void ProcessOrder()
    {
        string customerName = "John Smith";

        var products = new List<(string Name, decimal Price, int Quantity)>
        {
            ("Keyboard", 49.99m, 2),
            ("Mouse", 19.99m, 1),
            ("Monitor", 129.99m, 1)
        };

        decimal subtotal = 0;
        decimal discount = 0;
        decimal shippingCost = 5;

        Console.WriteLine("===== ORDER SUMMARY =====");
        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine();
        Console.WriteLine("Products:");

        foreach (var product in products)
        {
            decimal productTotal = product.Price * product.Quantity;
            subtotal += productTotal;

            Console.WriteLine(
                $"{product.Name} - {product.Quantity} x {product.Price}€ = {productTotal}€");
        }

        if (subtotal > 100)
        {
            discount = subtotal * 0.10m;
        }

        decimal discountedTotal = subtotal - discount;

        if (discountedTotal > 150)
        {
            shippingCost = 0;
        }

        decimal finalTotal = discountedTotal + shippingCost;

        Console.WriteLine();
        Console.WriteLine($"Subtotal: {subtotal}€");
        Console.WriteLine($"Discount: {discount}€");
        Console.WriteLine($"Shipping: {shippingCost}€");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Total: {finalTotal}€");
    }
}

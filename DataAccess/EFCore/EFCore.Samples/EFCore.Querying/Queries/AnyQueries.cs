using EFCore.Querying.Data;

namespace EFCore.Querying.Queries;

public class AnyQueries
{
    public static void RunQueries(ApplicationDbContext context)
    {
        Console.WriteLine("Any");
        Console.WriteLine($"Products? {context.Products.Any()}");
        Console.WriteLine($"Products over 200? {context.Products.Any(product => product.Price > 200)}");
        Console.WriteLine($"Products over 500? {context.Products.Any(product => product.Price > 500)}");
        Console.WriteLine($"Products over 1000? {context.Products.Any(product => product.Price > 1000)}");
    }
}

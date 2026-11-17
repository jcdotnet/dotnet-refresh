using EFCore.Querying.Data;
using EFCore.Querying.Models;

namespace EFCore.Querying.Queries;

public class FirstQueries
{
    public static void RunQueries(ApplicationDbContext context)
    {
        RunFirstQueries(context);
        RunFirstOrDefaultQueries(context);
    }

    public static void RunFirstQueries(ApplicationDbContext context)
    {
        var productOver500 = context.Products.First(product => product.Price > 500);
        Console.WriteLine(productOver500);
        try
        {
            // First throws an InvalidOperationException when no products match
            var productOver1000 = context.Products.First(product => product.Price > 1000);
            Console.WriteLine(productOver1000);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"First(): {ex.Message}");
        }
    }

    public static void RunFirstOrDefaultQueries(ApplicationDbContext context)
    {
        
        var productOver500 = context.Products.FirstOrDefault(product => product.Price > 500);
        Console.WriteLine(productOver500);

        // FirstOrDefault return null when no products match
        var productOver1000 = context.Products.FirstOrDefault(product => product.Price > 1000);
        
        Console.WriteLine(productOver1000?.ToString() ?? "No product found.");
    }
}

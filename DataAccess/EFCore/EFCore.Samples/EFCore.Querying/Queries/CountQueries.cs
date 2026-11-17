using EFCore.Querying.Data;

namespace EFCore.Querying.Queries;

public class CountQueries
{
    public static void RunQueries(ApplicationDbContext context)
    {
        Console.WriteLine("Count");
        Console.WriteLine($"Products: {context.Products.Count()}");
        Console.WriteLine($"Products over 200: {context.Products.Count(product => product.Price > 200)}");
        Console.WriteLine($"Products over 500: {context.Products.Count(product => product.Price > 500)}");
        Console.WriteLine($"Products over 1000: {context.Products.Count(product => product.Price > 1000)}");
    }
}

using EFCore.Querying.Data;
using EFCore.Querying.Models;

namespace EFCore.Querying.Queries;

public class SingleQueries
{
    public static void RunQueries(ApplicationDbContext context)
    {
        RunSingleQueries(context);
        RunSingleOrDefaultQueries(context);
    }

    private static void RunSingleQueries(ApplicationDbContext context)
    {
        try
        {
            // InvalidOperation Exception when multiple products found
            var productOver200 = context.Products.Single(product => product.Price > 200);
            Console.WriteLine(productOver200);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Multiple products found");
        }

        var productOver500 = context.Products.Single(product => product.Price > 500);
        Console.WriteLine(productOver500); // Laptop

        try
        {
            // InvalidOperation Exception when no matching products found
            var productOver1000 = context.Products.Single(product => product.Price > 1000);
            Console.WriteLine(productOver1000);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("No products found");
        }

    }

    private static void RunSingleOrDefaultQueries(ApplicationDbContext context)
    {
        try
        {
            // InvalidOperationException when multiple products found
            var productOver200 = context.Products.SingleOrDefault(product => product.Price > 200);
            Console.WriteLine(productOver200);
        }    
        catch (InvalidOperationException)
        {
            Console.WriteLine("Multiple products found");
        }

        var productOver500 = context.Products.SingleOrDefault(product => product.Price > 500);
        Console.WriteLine(productOver500);

        // null instead of exception when no matching products found
        var productOver1000 = context.Products.SingleOrDefault(product => product.Price > 1000);
        Console.WriteLine(productOver1000?.ToString() ?? "No products Found.");
    }

}

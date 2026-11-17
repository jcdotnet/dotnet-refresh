using EFCore.Querying.Models;

namespace EFCore.Querying.Data;

public  class DbInitializer
{
    public static void SeedData(ApplicationDbContext context)
    {
        if (context.Products.Any())
            return;

        // Id is generated automatically when the products are inserted
        context.Products.AddRange(
            new Product { Name = "Smartphone", Price = 400, Stock = 100 },
            new Product { Name = "Laptop", Price = 1000, Stock = 100 },
            new Product { Name = "Tablet", Price = 350, Stock = 50 },
            new Product { Name = "Monitor", Price = 250, Stock = 30 },
            new Product { Name = "Wireless Mouse", Price = 25, Stock = 0 },
            new Product { Name = "Keyboard", Price = 45, Stock = 75 }
        );

        context.SaveChanges();
    }
}

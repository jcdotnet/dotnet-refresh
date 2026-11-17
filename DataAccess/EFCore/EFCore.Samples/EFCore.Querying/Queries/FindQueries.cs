using EFCore.Querying.Data;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Querying.Queries;

public class FindQueries
{
    public static void RunQueries(ApplicationDbContext context)
    {
        // Find() searches by primary key, not by a LINQ predicate
        var laptop = context.Products.Find(2);
        Console.WriteLine(laptop);

        // Returns null when no matching products found
        var product = context.Products.Find(999);
        Console.WriteLine(product?.ToString() ?? "No products found");

        // Tracking: Find() returns the tracked entity without querying the database again
        var sameLaptop = context.Products.Find(2);

        // First and Single also returns the same reference, but they execute a database query on each call,
        // even if the entity is already tracked, so find is more efficient if the entituy is  already tracked
        Console.WriteLine(ReferenceEquals(laptop, sameLaptop)); // True

        // AsNoTracking() returns a new entity instance without tracking it.
        var sameLaptopNoTracking = context.Products.AsNoTracking().FirstOrDefault(product => product.Id == 2);
        Console.WriteLine(ReferenceEquals(laptop, sameLaptopNoTracking)); // False

        // Note: Find() does not support AsNoTracking() because it relies on the Change Tracker
        // Note: Find() also supports composite primary keys.
        //var entity = context.Entities.Find(keyValue1, keyValue2);
    }
}

using Dapper.Samples.Shared.Models;
using Microsoft.Data.Sqlite;

namespace Dapper.Queries.Commands;

public class ProductCommands
{
    public static async Task RunCommands(SqliteConnection connection)
    {
        // Inserting

        var insertQuery = """
        INSERT INTO Products (Name, Price, Stock)
        VALUES (@Name, @Price, @Stock)
        ON CONFLICT(Name) DO NOTHING;
        """;

        var desktop = new Product { Name = "Desktop", Price = 1499.99m, Stock = 10 };

        int affectedRows = await connection.ExecuteAsync(insertQuery, desktop);

        Console.WriteLine($"Inserting Desktop intro Products. Affected rows: {affectedRows}");

        // Updating

        var updateQuery = "UPDATE Products SET Price=@Price WHERE Name=@Name";

        affectedRows = await connection.ExecuteAsync(updateQuery, new { Name = "Desktop", Price = 999m });

        Console.WriteLine($"Updating Desktop. Affected rows: {affectedRows}");

        // Retrieving updated product
        
        var desktopQuery = "SELECT * FROM Products WHERE Name=@Name";
        
        desktop = await connection.QuerySingleOrDefaultAsync<Product>(desktopQuery, new { Name = "Desktop"});
        Console.WriteLine($"Updated desktop: {desktop}");

        // Deleting a product
        var deleteQuery = "DELETE FROM Products WHERE Id=@Id";

        affectedRows = await connection.ExecuteAsync(deleteQuery, new { desktop?.Id }); 

        Console.WriteLine($"Deleting Desktop. Affected rows: {affectedRows}");

        desktop = await connection.QuerySingleOrDefaultAsync<Product>(desktopQuery, new { Name = "Desktop" });
        Console.WriteLine(desktop is null ? "Desktop not found" : "Desktop is still in the Products table");
    }
}

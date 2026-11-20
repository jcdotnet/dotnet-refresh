using Dapper.Samples.Shared.Models;
using Microsoft.Data.Sqlite;

namespace Dapper.Samples.Shared.Data;

public class DatabaseInitializer
{
    public static void Initialize(SqliteConnection connection)
    {
        var createTableQuery =
        """
        CREATE TABLE IF NOT EXISTS Products (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,  
            Name TEXT NOT NULL UNIQUE,
            Description TEXT,
            Price TEXT NOT NULL,
            Stock INTEGER NOT NULL
        );
        """;
        connection.Execute(createTableQuery);

        var insertQuery = """
        INSERT INTO Products (Name, Price, Stock)
        VALUES (@Name, @Price, @Stock)
        ON CONFLICT(Name) DO NOTHING;
        """;

        Product[] products =
        [
            new() { Name = "Laptop", Price = 999.99m, Stock = 10 },
            new() { Name = "Mouse", Price = 12.99m, Stock = 50 },
            new() { Name = "Keyboard", Price = 49.99m, Stock = 20 }
        ];
        connection.Execute(insertQuery, products);
    }

}

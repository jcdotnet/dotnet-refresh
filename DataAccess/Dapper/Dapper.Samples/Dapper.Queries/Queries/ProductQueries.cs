using Dapper.Samples.Shared.Models;
using Microsoft.Data.Sqlite;
using System.Data;

namespace Dapper.Queries.Queries;

public class ProductQueries
{
    public static async Task RunQueries(SqliteConnection connection)
    {
        await Retrieving(connection);
        await Filtering(connection);

        await SqlInjection(connection);

        await DynamicParameters(connection);
    }

    public static async Task Retrieving(SqliteConnection connection)
    {
        var sql = "SELECT * FROM Products";

        // Without a generic type, QueryAsync() returns dynamic rows (DapperRow).
        //var products = await connection.QueryAsync(sql);

        // With Product, Dapper maps each row to a Product object.
        var products = await connection.QueryAsync<Product>(sql);

        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }

    public static async Task Filtering(SqliteConnection connection)
    {
        var sql = "SELECT * FROM Products WHERE Id = @Id";

        var products = await connection.QueryAsync<Product>(sql, new { Id = 1 });
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }

        sql = "SELECT * FROM Products WHERE Stock >= @Stock";

        products = await connection.QueryAsync<Product>(sql, new { Stock = 20 });
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }

        sql = "SELECT * FROM Products WHERE CAST(Price AS NUMERIC) > @MinPrice;";

        products = await connection.QueryAsync<Product>(sql, new { MinPrice = 100m });
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }

    public static async Task SqlInjection(SqliteConnection connection)
    {
        // Concatenation (unsafe)
        string name = "' OR 1=1 --";

        var unsafeSql = $"SELECT * FROM Products WHERE Name = '{name}'";

        var unsafeProducts = await connection.QueryAsync<Product>(unsafeSql);

        Console.WriteLine($"Unsafe query: {unsafeProducts.Count()} products");

        // Parameters (safe)
        var safeSql = "SELECT * FROM Products WHERE Name = @Name";

        var safeProducts = await connection.QueryAsync<Product>(safeSql, new { Name = name });

        Console.WriteLine($"Parameterized query: {safeProducts.Count()} products");

    }

    public static async Task DynamicParameters(SqliteConnection connection)
    {
        var sql = "SELECT * FROM Products WHERE Stock >= @MinStock AND Name <> @Name;";

        var parameters = new DynamicParameters();

        parameters.Add("MinStock", 20, DbType.Int32);
        parameters.Add("Name", "Desktop", DbType.String);

        var products = await connection.QueryAsync<Product>(sql, parameters);

        Console.WriteLine("Products other than Desktop with stock >= 20");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }

}

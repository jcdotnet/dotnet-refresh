using Dapper;
using Dapper.Samples.Shared.Data;
using Dapper.Samples.Shared.Models;
using Dapper.Transactions;
using Microsoft.Data.Sqlite;

Console.WriteLine("Dapper transactions");

using var connection = new SqliteConnection("Data Source=products.db");

await connection.OpenAsync();

DatabaseInitializer.Initialize(connection);

var selectQuery = "SELECT Id, Name, Stock FROM Products WHERE Id=@Id";

//  Testing a successful transfer

var mouse = await connection.QuerySingleAsync<Product>(selectQuery, new { Id = 2 });
Console.WriteLine($"Stock for {mouse.Name}: {mouse.Stock}");

var keyboard = await connection.QuerySingleAsync<Product>(selectQuery, new { Id = 3 });
Console.WriteLine($"Stock for {keyboard.Name}: {keyboard.Stock}");

Console.WriteLine("Transfering stock...");

await ProductTransactions.TransferStockAsync(connection, 2, 3, 1);

mouse = await connection.QuerySingleAsync<Product>(selectQuery, new { Id = 2 });
Console.WriteLine($"Stock for {mouse.Name}: {mouse.Stock}");

keyboard = await connection.QuerySingleAsync<Product>(selectQuery, new { Id = 3 });
Console.WriteLine($"Stock for {keyboard.Name}: {keyboard.Stock}");

//  Testing a rollback
Console.WriteLine("Transfering stock to a non-existent product...");

try
{
    await ProductTransactions.TransferStockAsync(connection, 2, 333, 1);
}
catch (Exception exception)
{
    Console.WriteLine(exception.Message);
}

mouse = await connection.QuerySingleAsync<Product>(selectQuery, new { Id = 2 });
Console.WriteLine($"Stock for {mouse.Name}: {mouse.Stock}");
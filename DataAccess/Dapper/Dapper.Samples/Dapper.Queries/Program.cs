using Dapper.Queries.Commands;
using Dapper.Queries.Data;
using Dapper.Queries.Queries;
using Microsoft.Data.Sqlite;

Console.WriteLine("Dapper!");

var connString = "Data Source=products.db";
using var connection = new SqliteConnection(connString);

connection.Open();

DatabaseInitializer.Initialize(connection);

await ProductQueries.RunQueries(connection);
await ProductCommands.RunCommands(connection);
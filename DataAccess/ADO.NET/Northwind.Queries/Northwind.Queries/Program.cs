using Microsoft.Data.SqlClient;
using Northwind.Queries.Demos;

// Northwind database:
// https://github.com/microsoft/sql-server-samples/tree/master/samples/databases/northwind-pubs

string connString = "Server=LENOVOJC;Database=Northwind;Integrated Security=True;TrustServerCertificate=True;";

using var connection = new SqlConnection(connString);

try
{
    connection.Open();

    // Retreiving, filtering and formating result sets
    QueryingDemo.RunDemos(connection);

    // Grouping and summarizing data
    AggregationDemo.RunDemos(connection);

    // Joins
    JoinsDemo.RunDemos(connection);

    // Subqueries
    SubqueriesDemo.RunDemos(connection);

    // DataModification
    DataModificationDemo.RunDemos(connection);

    // DatabaseObjects
    DatabaseObjectsDemo.RunDemos(connection);
}
catch (Exception exception) 
{
    Console.WriteLine($"Error: {exception.Message}");
}

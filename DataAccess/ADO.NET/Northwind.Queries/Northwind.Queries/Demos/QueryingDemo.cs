using Microsoft.Data.SqlClient;
using Northwind.Queries.Helpers;
using System.Diagnostics.Metrics;

namespace Northwind.Queries.Demos;

public class QueryingDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        GetEmployeeByCountry(connection, "USA");
    }

    private static void GetEmployeeByCountry(SqlConnection connection, string country)
    {
        const string query = """
            SELECT FirstName + ' ' + LastName AS Name, City
            FROM Employees
            WHERE Country = @Country
            ORDER BY LastName, FirstName;
            """;
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@Country", System.Data.SqlDbType.NVarChar, 15).Value = country;

        using var reader = command.ExecuteReader();

        ConsoleHelper.Print(reader, query, $"Employees in {country}");
    }
}

using Microsoft.Data.SqlClient;
using Northwind.Queries.Helpers;

namespace Northwind.Queries.Demos;

public class JoinsDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        var query = """
           SELECT
                o.OrderID,
                c.CompanyName,
                e.FirstName,
                e.LastName
            FROM Orders o
            INNER JOIN Customers c
                ON o.CustomerID = c.CustomerID
            INNER JOIN Employees e
                ON o.EmployeeID = e.EmployeeID;
        """;

        using var command = new SqlCommand(query, connection);

        using var reader = command.ExecuteReader();

        ConsoleHelper.Print(reader, query, "Joining multiple tables");
    }
}

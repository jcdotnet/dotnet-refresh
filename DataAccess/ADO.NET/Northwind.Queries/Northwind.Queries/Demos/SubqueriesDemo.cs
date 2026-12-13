using Microsoft.Data.SqlClient;
using Northwind.Queries.Helpers;

namespace Northwind.Queries.Demos;

public class SubqueriesDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        var query = """
            SELECT e.LastName, e.EmployeeID
            FROM Employees AS e
            WHERE EXISTS (
                SELECT 1
                FROM Orders AS o
                WHERE o.EmployeeID = e.EmployeeID
                  AND o.OrderDate = '19970509'
            );
            """;
        using var command = new SqlCommand(query, connection);

        using var reader = command.ExecuteReader();

        ConsoleHelper.Print(reader, query, "Employees who handled orders on a specific date");
    }
}

using Microsoft.Data.SqlClient;
using Northwind.Queries.Helpers;

namespace Northwind.Queries.Demos;

public class AggregationDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        const string query = """
            SELECT ProductID, SUM(Quantity) AS TotalQuantity
            FROM [Order Details]
            GROUP BY ProductID
            HAVING SUM(Quantity) > 1000;
            """;
        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        ConsoleHelper.Print(reader, query, 
            "Products with a total ordered quantity greater than 1000"
        );
    }
}

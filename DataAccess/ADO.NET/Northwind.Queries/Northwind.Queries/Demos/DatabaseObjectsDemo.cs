using Microsoft.Data.SqlClient;
using Northwind.Queries.Helpers;
using System.Data;

namespace Northwind.Queries.Demos;

public class DatabaseObjectsDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        GetOrdersByCustomer(connection);
    }

    private static void GetOrdersByCustomer(SqlConnection connection)
    {
        using var command = new SqlCommand("dbo.GetOrdersByCustomer", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@CustomerID", SqlDbType.NChar, 5).Value = "HANAR";

        using var reader = command.ExecuteReader();

        ConsoleHelper.Print(reader, "Stored Procedure", "Orders By Customer (HANAR)");
    }
}

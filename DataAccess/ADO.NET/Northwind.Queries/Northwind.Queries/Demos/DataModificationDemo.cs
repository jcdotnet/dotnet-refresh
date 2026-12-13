using Microsoft.Data.SqlClient;
using System.Data;

namespace Northwind.Queries.Demos;

public class DataModificationDemo
{
    public static void RunDemos(SqlConnection connection)
    {
        Transaction(connection);
        DataModification(connection);
    }

    private static void Transaction(SqlConnection connection)
    {
        // see demo with SQLite in DataAccess/Dapper/Dapper.Samples/Dapper.Transactions
    }

    private static void DataModification(SqlConnection connection)
    {
        int id; // Stores the ID of the supplier that we are going to add

        {
            // Inserting data
            var query = """
                INSERT INTO Suppliers (CompanyName, ContactName, Country)
                VALUES (@CompanyName, @ContactName, @Country);

                SELECT SCOPE_IDENTITY(); -- we need the ID to delete it later
                """;

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 40).Value = "Test";
            command.Parameters.Add("@ContactName", SqlDbType.NVarChar, 30).Value = "John Doe";
            command.Parameters.Add("@Country", SqlDbType.NVarChar, 15).Value = "Spain";

            id = Convert.ToInt32(command.ExecuteScalar());

            Console.WriteLine($"Inserted supplier with ID {id}");
        }
        {
            // Updating data
            var query = """
                UPDATE Suppliers
                SET ContactName = @ContactName
                WHERE SupplierID = @SupplierID;
                """;

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@ContactName", SqlDbType.NVarChar, 30).Value = "Jane Smith";
            command.Parameters.Add("@SupplierID", SqlDbType.Int).Value = id;

            int rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine($"Updated rows: {rowsAffected}");
        }
        {
            // Deleting data
            var query = """
                DELETE FROM Suppliers
                WHERE SupplierID = @SupplierID;
                """;

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@SupplierID", SqlDbType.Int).Value = id;

            int rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine($"Deleted rows: {rowsAffected}");
        }
    }
}
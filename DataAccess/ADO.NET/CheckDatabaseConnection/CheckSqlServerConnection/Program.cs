using Microsoft.Data.SqlClient;
using System.Data;

// Integrated Security: Uses Windows Authentication (default is False)
// TrustServerCertificate: Skips certificate validation (local development only)
string connString =
    "Server=(localdb)\\MSSQLLocalDB;Database=DatabaseConnectionLab;" +
    "Integrated Security=True;TrustServerCertificate=True;";

using var connection = new SqlConnection(connString);

try
{
    connection.Open();

    // Hello world
    {
        using var command = new SqlCommand("SELECT 'Hello World' AS Message; ", connection);

        // Returns the first column of the first row in the result set (e.g. COUNT, MAX, etc)
        Console.WriteLine(await command.ExecuteScalarAsync()); 
    }

    // Creating, inserting and retrieving
    {
        var createTableQuery = """
        IF OBJECT_ID('dbo.Users', 'U') IS NULL CREATE TABLE dbo.Users
        (
            Id INT IDENTITY PRIMARY KEY,
            Name NVARCHAR(100) NOT NULL,
            Email NVARCHAR(255) NOT NULL
        );
        """;

        using var command = new SqlCommand(createTableQuery, connection);

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }
    {
        var insertQuery = "INSERT INTO dbo.Users (Name, Email) VALUES (@Name, @Email);";

        using var command = new SqlCommand(insertQuery, connection);
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = "John Doe";
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = "john@example.com";

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }

    {
        var selectAllQuery = "SELECT Id, Name, Email FROM dbo.Users;";

        using var command = new SqlCommand(selectAllQuery, connection);

        using var reader = await command.ExecuteReaderAsync(); // Returns Reader

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string email = reader.GetString(2);

            Console.WriteLine($"{id} - {name} - {email}");
        }
    }

    {
        var selectByIdQuery = "SELECT * FROM dbo.Users WHERE Id = @Id; ";

        using var command = new SqlCommand(selectByIdQuery, connection);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = 1;

        using var reader = await command.ExecuteReaderAsync();

        if (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string email = reader.GetString(2);

            Console.WriteLine($"{id} - {name} - {email}");
        }
    }

    // Cleanup
    {
        using var command = new SqlCommand("TRUNCATE TABLE dbo.Users;", connection);

        await command.ExecuteNonQueryAsync();
    }

}
catch (SqlException sqlException)
{
    Console.WriteLine($"Error: {sqlException.Message}");
}
using MySqlConnector;

string connString = "Server=localhost;Database=database_connection_lab;User ID=root;";

using var connection = new MySqlConnection(connString);

try
{
    await connection.OpenAsync();
    Console.WriteLine("¡Conexión establecida con éxito!");

    // Hello World
    {
        await using var command = new MySqlCommand("SELECT 'Hello World' AS Message;", connection);

        // Returns the first column of the first row in the result set
        Console.WriteLine("Message: " + await command.ExecuteScalarAsync());
    }

    // Creating, Retrieving, Deleting
    {
        // MySQL recommends using utf8mb4 instead of utf8/utf8mb3 (deprecated)
        var createTableQuery = """
        CREATE TABLE IF NOT EXISTS users
        (
            id INT AUTO_INCREMENT PRIMARY KEY,
            name VARCHAR(100) NOT NULL,
            email VARCHAR(255) NOT NULL
        ) CHARACTER SET utf8mb4;
        """;

        using var command = new MySqlCommand(createTableQuery, connection);

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }

    {
        var insertQuery = "INSERT INTO users (name, email) VALUES (@Name, @Email);";

        await using var command = new MySqlCommand(insertQuery, connection);

        command.Parameters.Add("@Name", MySqlDbType.VarChar, 100).Value = "John Doe";
        command.Parameters.Add("@Email", MySqlDbType.VarChar, 255).Value = "john@example.com";

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }

    {
        var selectAllQuery = "SELECT id, name, email FROM users;";

        using var command = new MySqlCommand(selectAllQuery, connection);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string email = reader.GetString(2);

            Console.WriteLine($"{id} - {name} - {email}");
        }
    }
    {
        using var command = new MySqlCommand("SELECT COUNT(*) FROM users", connection);

        Console.WriteLine("Users count: " + await command.ExecuteScalarAsync());
    }
    {
        var selectByIdQuery = "SELECT id, name, email FROM users WHERE id = @Id;";

        using var command = new MySqlCommand(selectByIdQuery, connection);

        command.Parameters.Add("@Id", MySqlDbType.Int32).Value = 1;

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string email = reader.GetString(2);

            Console.WriteLine($"{id} - {name} - {email}");
        }
    }

    // Cleanup
    {
        await using var command = new MySqlCommand("TRUNCATE TABLE users;", connection);

        await command.ExecuteNonQueryAsync();
    }
}
catch (MySqlException exception)
{
    Console.WriteLine($"Error: {exception.Message}");
}
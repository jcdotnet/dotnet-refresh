using Npgsql;
using NpgsqlTypes;

// Using PostgreSQL running in a Docker container
var connString = "Host=localhost;Port=5434;Username=postgres;Password=postgres;Database=database_connection_lab";

await using var dataSource = NpgsqlDataSource.Create(connString);

try {
    await using var connection = await dataSource.OpenConnectionAsync();

    // Hello World
    {
        await using var command = new NpgsqlCommand("SELECT 'Hello World' AS Message;", connection);
        var result = await command.ExecuteScalarAsync();

        Console.WriteLine(await command.ExecuteScalarAsync());
    }

    // Creating, inserting and retrieving
    {
        // PostgreSQL uses UTF-8 encoding, so VARCHAR supports Unicode and NVARCHAR is not needed
        var createTableQuery = """
        CREATE TABLE IF NOT EXISTS public.users
        (
            id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            name VARCHAR(100) NOT NULL,
            email VARCHAR(255) NOT NULL
        );
        """;

        using var command = new NpgsqlCommand(createTableQuery, connection);

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }

    {
        var insertQuery = "INSERT INTO public.users (name, email) VALUES (@Name, @Email);";

        using var command = new NpgsqlCommand(insertQuery, connection);
        command.Parameters.Add("@Name", NpgsqlDbType.Varchar, 100).Value = "John Doe";
        command.Parameters.Add("@Email", NpgsqlDbType.Varchar, 255).Value = "john@example.com";

        await command.ExecuteNonQueryAsync(); // Returns affected rows
    }

    {
        var selectAllQuery = "SELECT id, name, email FROM users;";

        using var command = new NpgsqlCommand(selectAllQuery, connection);

        using var reader = await command.ExecuteReaderAsync(); // Returns Reader

        while (await reader.ReadAsync())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string email = reader.GetString(2);

            Console.WriteLine($"{id} - {name} - {email}");
        }
    }

    {
        var selectByIdQuery = "SELECT * FROM users WHERE id = @Id; ";

        using var command = new NpgsqlCommand(selectByIdQuery, connection);

        command.Parameters.Add("@Id", NpgsqlDbType.Integer).Value = 1;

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
        using var command = new NpgsqlCommand("TRUNCATE TABLE public.users RESTART IDENTITY;", connection);

        await command.ExecuteNonQueryAsync();
    }


}
catch (NpgsqlException exception)
{
    Console.WriteLine($"Error: {exception.Message}");
}
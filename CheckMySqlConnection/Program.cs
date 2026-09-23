using MySql.Data.MySqlClient;

string connString = "Server=localhost;Database=laboratorio;User ID=root;";

using (MySqlConnection connection = new MySqlConnection(connString))
{
    try
    {
        connection.Open();
        Console.WriteLine("¡Conexión establecida con éxito!");

        // Ejemplo de consulta SELECT
        string sql = "SELECT COUNT(*) FROM usuarios";
        MySqlCommand cmd = new MySqlCommand(sql, connection);

        object result = cmd.ExecuteScalar();
        Console.WriteLine($"Total de filas: {result}");
    }
    catch (MySqlException ex)
    {
        Console.WriteLine($"Error de conexión: {ex.Message}");
    }
}

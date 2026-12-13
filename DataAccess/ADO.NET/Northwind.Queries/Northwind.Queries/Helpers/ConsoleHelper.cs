using Microsoft.Data.SqlClient;

namespace Northwind.Queries.Helpers;

public class ConsoleHelper
{
    public static void Print(SqlDataReader reader, string query, string? title = null)
    {
        // Title
        if (!string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine();
            Console.WriteLine(title.ToUpper());
            Console.WriteLine(new string('=', 40));
        }

        Console.WriteLine(query);
        Console.WriteLine(new string('-', 40));

        // Column headers
        for (int i = 0; i < reader.FieldCount; i++)
        {
            Console.Write($"{reader.GetName(i), -20}");
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', 40));

        // Rows
        while (reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString() ?? "";

                Console.Write($"{value, -20}");
            }

            Console.WriteLine();
        }
    }

}

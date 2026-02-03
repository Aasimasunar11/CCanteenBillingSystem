// (LOGIN)
using MySql.Data.MySqlClient;

public class DatabaseHelper
{
    public static void Execute(string query)
    {
        using var conn = DatabaseConnection.GetConnection();
        new MySqlCommand(query, conn).ExecuteNonQuery();
    }
}



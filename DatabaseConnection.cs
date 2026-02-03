using MySql.Data.MySqlClient;

public class DatabaseConnection
{
    public static MySqlConnection GetConnection()
    {
        var conn = new MySqlConnection(
            "server=localhost;user=root;password=;database=canteen_db;");
        conn.Open();
        return conn;
    }
}

using MySql.Data.MySqlClient;

public class ReadWriteData
{
    public static void ShowProducts()
    {
        using var conn = DatabaseConnection.GetConnection();
        var cmd = new MySqlCommand("SELECT * FROM products", conn);
        var rd = cmd.ExecuteReader();

        while (rd.Read())
        {
            Console.WriteLine($"{rd["id"]}. {rd["name"]} - {rd["price"]}");
        }
    }

    public static bool TryGetProduct(int id, out string name, out decimal price)
    {
        name = "";
        price = 0;

        using var conn = DatabaseConnection.GetConnection();
        var cmd = new MySqlCommand(
            "SELECT name, price FROM products WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var rd = cmd.ExecuteReader();

        if (rd.Read())
        {
            name = rd.GetString(0);
            price = rd.GetDecimal(1);
            return true;
        }

        return false;
    }
}

// (ADD ITEM)
using MySql.Data.MySqlClient;


public class InsertDataIntoTable
{
    public static void InsertProduct(string name, decimal price)
    {
        using var conn = DatabaseConnection.GetConnection();
        var cmd = new MySqlCommand(
            "INSERT INTO products(name, price) VALUES(@n, @p)", conn);

        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@p", price);
        cmd.ExecuteNonQuery();
    }
}

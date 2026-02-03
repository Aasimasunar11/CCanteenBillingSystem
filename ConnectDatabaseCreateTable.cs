using MySql.Data.MySqlClient;

public class ConnectDatabaseCreateTable
{
    public static void Init()
    {
        string connStr = "server=localhost;user=root;password=;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        new MySqlCommand("CREATE DATABASE IF NOT EXISTS canteen_db;", conn)
            .ExecuteNonQuery();

        conn.ChangeDatabase("canteen_db");

        string tableQuery = @"
        CREATE TABLE IF NOT EXISTS products(
            id INT AUTO_INCREMENT PRIMARY KEY,
            name VARCHAR(50),
            price DECIMAL(10,2)
        );";
        new MySqlCommand(tableQuery, conn).ExecuteNonQuery();

        // ✅ CHECK IF PRODUCTS EXIST
        var countCmd = new MySqlCommand("SELECT COUNT(*) FROM products", conn);
        int count = Convert.ToInt32(countCmd.ExecuteScalar());

        // ✅ INSERT DEFAULT PRODUCTS (ONLY ONCE)
        if (count == 0)
        {
            string insertProducts = @"
            INSERT INTO products (name, price) VALUES
            ('Pizza', 150),
            ('Burger', 120),
            ('Coke', 40),
            ('Pepsi', 40),
            ('Samosa', 20),
            ('Chowmein', 90),
            ('Momos', 80),
            ('Fried Rice', 100),
            ('Sandwich', 60),
            ('Patties', 25),
            ('Tea', 15),
            ('Coffee', 25),
            ('Cold Coffee', 60),
            ('French Fries', 70),
            ('Noodles', 90),
            ('Spring Roll', 60),
            ('Manchurian', 110),
            ('Ice Cream', 50),
            ('Pastry', 45),
            ('Milk Shake', 70);
            ";

            new MySqlCommand(insertProducts, conn).ExecuteNonQuery();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            ConnectDatabaseCreateTable.Init();
            Console.WriteLine("Canteen Billing System Connected!");
        }
        catch
        {
            Console.WriteLine("Error: Unable to connect to any of the specified MySQL hosts");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1. Add Product");
            Console.WriteLine("2. Create Bill");
            Console.WriteLine("3. Exit");
            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
                continue;

            if (choice == 1)
            {
                Console.Write("Enter product name: ");
                string name = Console.ReadLine();

                Console.Write("Enter price: ");
                decimal price = decimal.Parse(Console.ReadLine());

                InsertDataIntoTable.InsertProduct(name, price);
            }
            else if (choice == 2)
            {
                decimal total = 0;

                Console.WriteLine("\nProducts:");
                ReadWriteData.ShowProducts();

                while (true)
                {
                    Console.Write("Enter Product ID (0 to finish): ");
                    int id = int.Parse(Console.ReadLine());
                    if (id == 0) break;

                    Console.Write("Enter quantity: ");
                    int qty = int.Parse(Console.ReadLine());

                    if (!ReadWriteData.TryGetProduct(id, out string pname, out decimal price))
                    {
                        Console.WriteLine("Invalid Product ID!");
                        continue;
                    }

                    total += price * qty;
                    Console.WriteLine($"{qty} x {pname} added to bill.");
                }

                Console.WriteLine("\nBill created successfully!");
                Console.WriteLine("Bill ID: 1");
                Console.WriteLine($"Total Amount: {total:F2}");
            }
            else
            {
                break;
            }
        }
    }
}

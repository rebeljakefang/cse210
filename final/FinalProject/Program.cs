using System;

class Program
{
    static void Main(string[] args)
    {
        Inventory inventory = new Inventory();
        InventoryReport report = new InventoryReport();

        string choice = "";

        while (choice != "10")
        {
            DisplayMenu();
            choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter product name: ");
                string name = Console.ReadLine();

                Product product = new Product(name, 1, 0);
                inventory.AddProduct(product);

                Console.WriteLine("Product added.");
            }
            else if (choice == "4")
            {
                report.DisplayInventory(inventory.GetProducts());
            }
            else if (choice == "10")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Not implemented yet.");
            }

            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Inventory Management System");
        Console.WriteLine("1. Add Product");
        Console.WriteLine("2. Remove Product");
        Console.WriteLine("3. Update Quantity");
        Console.WriteLine("4. Display Inventory");
        Console.WriteLine("5. Display Low Stock");
        Console.WriteLine("6. Display Total Value");
        Console.WriteLine("7. Display Transactions");
        Console.WriteLine("8. Save Inventory");
        Console.WriteLine("9. Load Inventory");
        Console.WriteLine("10. Quit");
        Console.Write("Select an option: ");
    }
}
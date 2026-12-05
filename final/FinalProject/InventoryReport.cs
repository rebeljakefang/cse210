using System;
using System.Collections.Generic;

public class InventoryReport
{
    public void DisplayInventory(List<Product> products)
    {
        foreach (Product product in products)
        {
            Console.WriteLine(product.GetDetails());
        }
    }

    public void DisplayLowStock(List<Product> products)
    {
        
    }

    public void DisplayTotalValue(List<Product> products)
    {
        
    }

    public void DisplayTransactions(List<Transaction> transactions)
    {
        
    }
}
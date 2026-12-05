using System.Collections.Generic;

public class Inventory
{
    private List<Product> _products = new List<Product>();
    private List<Transaction> _transactions = new List<Transaction>();

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public void RemoveProduct(string name)
    {
       
    }

    public Product FindProduct(string name)
    {
       return null;
    }

    public void UpdateQuantity(string name, int quantity)
    {
        
    }

    public List<Product> GetProducts()
    {
        return _products;
    }

    public List<Transaction> GetTransactions()
    {
        return _transactions;
    }
}
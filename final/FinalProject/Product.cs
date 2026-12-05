public class Product
{
    private string _name;
    private int _quantity;
    private double _price;

    public Product(string name, int quantity, double price)
    {
        _name = name;
        _quantity = quantity;
        _price = price;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetQuantity()
    {
        return _quantity;
    }

    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }

    public double GetValue()
    {
        return _quantity * _price;
    }

    public virtual string GetDetails()
    {
        return $"{_name} - Quantity: {_quantity} - Price: ${_price}";
    }
}
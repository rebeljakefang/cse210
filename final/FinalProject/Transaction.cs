public class Transaction
{
    private string _productName;
    private int _quantityChange;

    public Transaction(string productName, int quantityChange)
    {
        _productName = productName;
        _quantityChange = quantityChange;
    }

    public string GetDetails()
    {
        return $"{_productName} - Quantity Change: {_quantityChange}";
    }
}
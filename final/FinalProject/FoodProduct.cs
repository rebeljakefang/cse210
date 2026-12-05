public class FoodProduct : Product
{
    private string _expirationDate;

    public FoodProduct(string name, int quantity, double price, string expirationDate)
        : base(name, quantity, price)
    {
        _expirationDate = expirationDate;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" - Expiration: {_expirationDate}";
    }
}
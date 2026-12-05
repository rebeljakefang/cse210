public class ElectronicProduct : Product
{
    private int _warrantyMonths;

    public ElectronicProduct(string name, int quantity, double price, int warrantyMonths)
        : base(name, quantity, price)
    {
        _warrantyMonths = warrantyMonths;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" - Warranty: {_warrantyMonths} months";
    }
}
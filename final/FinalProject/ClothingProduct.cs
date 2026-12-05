public class ClothingProduct : Product
{
    private string _size;

    public ClothingProduct(string name, int quantity, double price, string size)
        : base(name, quantity, price)
    {
        _size = size;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" - Size: {_size}";
    }
}
abstract class Product
{
    protected string productId;
    protected string productName;
    protected double productPrice;

    public Product(string id, string name, double price)
    {
        productId = id;
        productName = name;
        productPrice = price;
    }

    public string ProductId
    {
        get { return productId; }
    }

    public string ProductName
    {
        get { return productName; }
    }

    public double ProductPrice
    {
        get { return productPrice; }
    }

    public abstract double computeTax();
}

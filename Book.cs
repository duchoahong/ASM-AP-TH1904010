class Book : Product
{
    public Book(string id, string name, double price) : base(id, name, price)
    {
    }

    public override double computeTax()
    {
        return productPrice * 5 / 100;
    }
}

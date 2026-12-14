class Phone : Product
{
    public Phone(string id, string name, double price) : base(id, name, price)
    {
    }

    public override double computeTax()
    {
        return productPrice * 10 / 100;
    }
}

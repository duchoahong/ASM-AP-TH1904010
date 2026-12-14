using System;

class Program
{
    static void Main(string[] args)
    {
        Product[] products = new Product[5];
        products[0] = new Book("B01", "C# Programming", 120);
        products[1] = new Book("B02", "Database Systems", 200);
        products[2] = new Book("B03", "Software Engineering", 150);
        products[3] = new Phone("P01", "Galaxy S24", 800);
        products[4] = new Phone("P02", "iPhone 15", 1000);

        double totalBookTax = 0;
        double totalPhoneTax = 0;

        Console.WriteLine("{0,-6}{1,-8}{2,-24}{3,10}{4,10}", "Type", "ID", "Name", "Price", "Tax");
        Console.WriteLine(new string('-', 58));

        foreach (Product p in products)
        {
            string type = "";
            double tax = p.computeTax();

            if (p is Book)
            {
                type = "Book";
                totalBookTax += tax;
            }
            else if (p is Phone)
            {
                type = "Phone";
                totalPhoneTax += tax;
            }

            Console.WriteLine("{0,-6}{1,-8}{2,-24}{3,10:N2}{4,10:N2}", type, p.ProductId, p.ProductName, p.ProductPrice, tax);
        }

        Console.WriteLine(new string('-', 58));
        Console.WriteLine("Total tax of books : {0:N2}", totalBookTax);
        Console.WriteLine("Total tax of phones: {0:N2}", totalPhoneTax);
        Console.WriteLine("Total tax          : {0:N2}", totalBookTax + totalPhoneTax);

        Console.ReadKey();
    }
}

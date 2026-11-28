using System;

class Product
{
    // Properties
    public string ProductName { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public double TotalPrice
    {
        get
        {
            return Price * Quantity;
        }
    }

    
    public double Discount
    {
        get
        {
            if (TotalPrice >= 10000)
            {
                return TotalPrice * 0.15;
            }
            else if (TotalPrice >= 5000)
            {
                return TotalPrice * 0.10;
            }
            else
            {
                return 0;
            }
        }
    }

    public double FinalPrice
    {
        get
        {
            return TotalPrice - Discount;
        }
    }
}

class A2P5
{
    static void Main()
    {
        Product product = new Product();

        product.ProductName = "Laptop";
        product.Price = 6000;
        product.Quantity = 2;

        Console.WriteLine("Product Name: " + product.ProductName);
        Console.WriteLine("Price: ₹" + product.Price);
        Console.WriteLine("Quantity: " + product.Quantity);
        Console.WriteLine("Total Price: ₹" + product.TotalPrice);
        Console.WriteLine("Discount: ₹" + product.Discount);
        Console.WriteLine("Final Price: ₹" + product.FinalPrice);
    }
}
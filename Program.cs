using System;

class Coffee
{
    public string name;
    public string size;
    public double price;

    public Coffee(string name, string size, double price)
    {
        this.name = name;
        this.size = size;
        this.price = price;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Coffee: " + name);
        Console.WriteLine("Size: " + size);
        Console.WriteLine("Price: $" + price);
    }

    public double GetPrice()
    {
        return price;
    }

    public void MakeCoffee()
    {
        Console.WriteLine("Making " + name + "...");
        Console.WriteLine("Your " + size + " " + name + " is ready!");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Coffee Shop ===");
        Console.WriteLine();

        Coffee coffee1 = new Coffee("Espresso", "small", 2.50);
        Coffee coffee2 = new Coffee("Cappuccino", "medium", 3.75);
        Coffee coffee3 = new Coffee("Latte", "large", 4.50);

        Console.WriteLine("Order 1:");
        coffee1.ShowInfo();
        Console.WriteLine();

        Console.WriteLine("Order 2:");
        coffee2.ShowInfo();
        Console.WriteLine();

        Console.WriteLine("Order 3:");
        coffee3.ShowInfo();
        Console.WriteLine();

        Console.WriteLine("Making the orders...");
        Console.WriteLine();
        coffee1.MakeCoffee();
        Console.WriteLine();
        coffee2.MakeCoffee();
        Console.WriteLine();
        coffee3.MakeCoffee();
        Console.WriteLine();

        double total = coffee1.GetPrice() + coffee2.GetPrice() + coffee3.GetPrice();
        Console.WriteLine("Total: $" + total);

        Console.WriteLine("Thank you!");
    }
}

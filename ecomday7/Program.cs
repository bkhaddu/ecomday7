using System;
using System.Collections.Generic;

// Product class
class Product
{
    private string name;
    private double price;
    private int quantity;

    // Property for Name
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    // Property for Price (Validation: cannot be negative)
    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                Console.WriteLine("Price cannot be negative!");
            else
                price = value;
        }
    }

    // Property for Quantity (Validation: cannot be negative)
    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
                Console.WriteLine("Quantity cannot be negative!");
            else
                quantity = value;
        }
    }

    // Constructor
    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    // Display method
    public void Display()
    {
        Console.WriteLine($"Name: {Name}, Price: {Price}, Quantity: {Quantity}");
    }
}

// Product Collection with Indexer
class ProductInventory
{
    private List<Product> products = new List<Product>();

    // Indexer
    public Product this[int index]
    {
        get
        {
            if (index >= 0 && index < products.Count)
                return products[index];
            else
                throw new IndexOutOfRangeException("Invalid index!");
        }
        set
        {
            if (index >= 0 && index < products.Count)
                products[index] = value;
            else
                throw new IndexOutOfRangeException("Invalid index!");
        }
    }

    // Add product
    public void AddProduct(Product p)
    {
        products.Add(p);
    }

    // Display all products
    public void DisplayAll()
    {
        for (int i = 0; i < products.Count; i++)
        {
            Console.Write($"Index {i}: ");
            products[i].Display();
        }
    }
}

// Main Program
class Program
{
    static void Main()
    {
        ProductInventory inventory = new ProductInventory();

        // Adding products
        inventory.AddProduct(new Product("Laptop", 80000, 10));
        inventory.AddProduct(new Product("Phone", 30000, 20));
        inventory.AddProduct(new Product("Tablet", 20000, 15));

        Console.WriteLine("Initial Inventory:");
        inventory.DisplayAll();

        // Access using indexer
        Console.WriteLine("\nAccess product at index 1:");
        inventory[1].Display();

        // Modify using indexer
        Console.WriteLine("\nUpdating product at index 1...");
        inventory[1] = new Product("Smartphone", 35000, 25);

        Console.WriteLine("\nUpdated Inventory:");
        inventory.DisplayAll();

        // Test validation
        Console.WriteLine("\nTrying invalid values:");
        inventory[0].Price = -500;     // Should show error
        inventory[0].Quantity = -10;  // Should show error
    }
}

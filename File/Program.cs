
using System;
using System.IO;
class Customer
{
    private int customerId;
    private string name;
    private string feedback;

    public Customer(int customerId, string name, string feedback)
    {
        this.customerId = customerId;
        this.name = name;
        this.feedback = feedback;
    }

    public int CustomerId
    {
        get { return customerId; }
    }

    public string Name
    {
        get { return name; }
    }

    public string Feedback
    {
        get { return feedback; }
    }

    public void Display()
    {
        Console.WriteLine("Customer ID : " + CustomerId);
        Console.WriteLine("Name        : " + Name);
        Console.WriteLine("Feedback    : " + Feedback);
    }
}

class Program
{
    static string fileName = "feedback.txt";

    static void AddFeedback()
    {
        try
        {
            Console.Write("How many customers? ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Enter a positive number.");
                return;
            }

            Customer[] customers = new Customer[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Customer " + (i + 1));

                Console.Write("Customer ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Feedback: ");
                string feedback = Console.ReadLine();

                customers[i] = new Customer(id, name, feedback);
            }

            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                foreach (Customer customer in customers)
                {
                    writer.WriteLine("Customer ID: " + customer.CustomerId);
                    writer.WriteLine("Name: " + customer.Name);
                    writer.WriteLine("Feedback: " + customer.Feedback);
                }
            }

            Console.WriteLine("Feedback saved successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input! Enter a valid numeric value.");
        }
        catch (IOException ex)
        {
            Console.WriteLine("File error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Access denied: " + ex.Message);
        }
    }

    static void ReadFeedback()
    {
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("No feedback file found. Add feedback first.");
                return;
            }

            Console.WriteLine("ALL CUSTOMER FEEDBACK");

            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("Error reading file: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Access denied: " + ex.Message);
        }
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("CUSTOMER FEEDBACK SYSTEM");
            Console.WriteLine("1. Add Customer Feedback");
            Console.WriteLine("2. View All Feedback");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddFeedback();
                    break;

                case "2":
                    ReadFeedback();
                    break;

                case "3":
                    Console.WriteLine("Thank you!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}

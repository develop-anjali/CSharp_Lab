using System;

class Employee
{
   
    private string name;
    private double salary;

    
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    
    public double Salary
    {
        get { return salary; }
        set
        {
            if (value >= 10000)
            {
                salary = value;
            }
            else
            {
                Console.WriteLine("Invalid Salary");
            }
        }
    }
}

class Program2
{
    static void Main()
    {
        Employee emp = new Employee();

        emp.Name = "Harsh";
        emp.Salary = 25000;

        // Display details
        Console.WriteLine("Employee Details:");
        Console.WriteLine("Name: " + emp.Name);
        Console.WriteLine("Salary: " + emp.Salary);
    }
}
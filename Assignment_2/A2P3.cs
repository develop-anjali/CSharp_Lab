using System;

class Employee
{
    public string Name { get; set; }
    public double BasicSalary { get; set; }
    public int Experience { get; set; }

    public double Bonus
    {
        get
        {
            if (Experience >= 10)
            {
                return BasicSalary * 0.20;
            }
            else if (Experience >= 5)
            {
                return BasicSalary * 0.10;
            }
            else
            {
                return BasicSalary * 0.05;
            }
        }
    }
}

class A2P3
{
    static void Main()
    {
        Employee employee = new Employee();

        employee.Name = "Harsh";
        employee.BasicSalary = 50000;
        employee.Experience = 7;

        Console.WriteLine("Employee Name: " + employee.Name);
        Console.WriteLine("Basic Salary: ₹" + employee.BasicSalary);
        Console.WriteLine("Experience: " + employee.Experience + " years");
        Console.WriteLine("Bonus: ₹" + employee.Bonus);
    }
}
using System;

class Employee
{
    private double salary;

    public double Salary
    {
        get
        {
            return salary;
        }
        set
        {
            salary = value;
        }
    }
}

class program
{
    static void Main()
    {
        Employee emp = new Employee();

        emp.Salary = 50000;

        Console.WriteLine("Employee Salary: " + emp.Salary);
    }
}
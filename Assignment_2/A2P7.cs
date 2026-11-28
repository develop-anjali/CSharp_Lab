using System;

class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public double BasicSalary { get; set; }
    public double HRA
    {
        get
        {
            return BasicSalary * 0.20;
        }
    }

    public double DA
    {
        get
        {
            return BasicSalary * 0.10;
        }
    }

    public double GrossSalary
    {
        get
        {
            return BasicSalary + HRA + DA;
        }
    }

    public double Tax
    {
        get
        {
            if (GrossSalary > 100000)
            {
                return GrossSalary * 0.20;
            }
            else if (GrossSalary > 50000)
            {
                return GrossSalary * 0.10;
            }
            else
            {
                return GrossSalary * 0.05;
            }
        }
    }

    public double NetSalary
    {
        get
        {
            return GrossSalary - Tax;
        }
    }
}

class A2P7
{
    static void Main()
    {
        Employee employee = new Employee();

        employee.EmployeeId = 101;
        employee.Name = "Harsh";
        employee.BasicSalary = 80000;

        Console.WriteLine("----- Employee Salary Statement -----");
        Console.WriteLine("Employee ID   : " + employee.EmployeeId);
        Console.WriteLine("Employee Name : " + employee.Name);
        Console.WriteLine("Basic Salary  : ₹" + employee.BasicSalary);
        Console.WriteLine("HRA           : ₹" + employee.HRA);
        Console.WriteLine("DA            : ₹" + employee.DA);
        Console.WriteLine("Gross Salary  : ₹" + employee.GrossSalary);
        Console.WriteLine("Tax           : ₹" + employee.Tax);
        Console.WriteLine("Net Salary    : ₹" + employee.NetSalary);
    }
}
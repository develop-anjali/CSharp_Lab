using System;

public class Student
{
    public string Name = "Mukul Sharma";

    private int Age = 20;

    protected string Department = "Computer Applications";

    internal double CGPA = 7.5;

    protected internal string College = "GLA University";

    private protected string Address = "Bulandshahr";

    public void Display()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("CGPA: " + CGPA);
        Console.WriteLine("College: " + College);
        Console.WriteLine("Address: " + Address);
    }
}
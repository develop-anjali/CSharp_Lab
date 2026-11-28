using System;

public class GraduateStudent : Student
{
    public void ShowData()
    {
        Console.WriteLine("Name: " + Name);
        // Console.WriteLine("Age: " + Age);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("CGPA: " + CGPA);
        Console.WriteLine("College: " + College);
        Console.WriteLine("Address: " + Address);
    }
}
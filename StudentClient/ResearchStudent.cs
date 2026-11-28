using System;
using StudentLibrary;

public class ResearchStudent : Student
{
    public void ShowData()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("College: " + College);

        // Console.WriteLine(Age);
        // Console.WriteLine(CGPA);
        // Console.WriteLine(Address);
    }
}
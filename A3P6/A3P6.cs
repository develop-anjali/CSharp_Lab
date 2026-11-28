using System;

class A3P6
{
    static void Main(string[] args)
    {
        Student student1 = new Student(
            101,
            "Harsh",
            "MCA",
            2
        );

        Student student2 = new Student(
            101,
            "Harsh",
            "MCA",
            2
        );

        Console.WriteLine("Student 1:");
        Console.WriteLine(student1);

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine(student2);

        if (student1 == student2)
        {
            Console.WriteLine("\nBoth students are equal.");
        }
        else
        {
            Console.WriteLine("\nBoth students are not equal.");
        }
    }
}
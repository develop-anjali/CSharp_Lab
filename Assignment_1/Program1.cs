using System;

class Student
{
    
    private string name;
    private int marks;

    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }

    public int Marks
    {
        get
        {
            return marks;
        }
        set
        {
            marks = value;
        }
    }
}

class Program1
{
    static void Main()
    {
        Student student = new Student();

        student.Name = "Rahul";
        student.Marks = 85;

        Console.WriteLine("Student Name: " + student.Name);
        Console.WriteLine("Student Marks: " + student.Marks);
    }
}
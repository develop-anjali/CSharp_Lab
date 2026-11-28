using System;

public class TestStudent
{
    public void TestAccess()
    {
        Student student = new Student();

        Console.WriteLine(student.Name);        // public
        // Console.WriteLine(student.Age);      // private
        // Console.WriteLine(student.Department); // protected
        Console.WriteLine(student.CGPA);        // internal
        Console.WriteLine(student.College);     // protected internal
        // Console.WriteLine(student.Address);  // private protected
    }
}
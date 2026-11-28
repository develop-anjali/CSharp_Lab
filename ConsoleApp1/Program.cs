using System;

class Program
{
    static void Main()
    {
        Student student = new Student();

        student.Display();

        TestStudent test = new TestStudent();

        test.TestAccess();

        GraduateStudent graduate = new GraduateStudent();

        graduate.ShowData();
    }
}
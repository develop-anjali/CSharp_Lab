using System;
using UniversityLibrary;

namespace AttendanceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student(
                102,
                "Harsh Thakur",
                "MCA",
                "GLA University"
            );

            Console.WriteLine("ATTENDANCE APPLICATION");

            student.DisplayDetails();

            Console.ReadLine();
        }
    }
}
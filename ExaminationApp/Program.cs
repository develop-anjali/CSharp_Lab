using System;
using UniversityLibrary;

namespace ExaminationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student(
                101,
                "Ramendra Singh SEngar",
                "MCA",
                "GLA University"
            );

            Console.WriteLine("EXAMINATION APPLICATION");

            student.DisplayDetails();

            Console.ReadLine();
        }
    }
}
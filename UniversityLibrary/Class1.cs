using System;

namespace UniversityLibrary
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public string University { get; set; }

        public Student(int studentId, string name,
                       string course, string university)
        {
            StudentId = studentId;
            Name = name;
            Course = course;
            University = university;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Student ID: " + StudentId);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Course: " + Course);
            Console.WriteLine("University: " + University);
        }
    }
}
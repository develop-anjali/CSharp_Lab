using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P1
    {
        static void Main1(string[] args)
        {
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Roll Number: ");
            int rollNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks: ");
            double marks = Convert.ToDouble(Console.ReadLine());

            
            Console.WriteLine("\n----- Student Details -----");
            Console.WriteLine("Name        : " + name);
            Console.WriteLine("Roll Number : " + rollNumber);
            Console.WriteLine("Marks       : " + marks);
        }
    }
}

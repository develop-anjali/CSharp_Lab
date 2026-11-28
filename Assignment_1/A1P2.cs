using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P2
    {
        static void Main2(string[] args)
        {

            Console.Write("Enter first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            int quotient = num1 / num2;
            int remainder = num1 % num2;


            Console.WriteLine("\n----- Results -----");
            Console.WriteLine("Sum        : " + sum);
            Console.WriteLine("Difference : " + difference);
            Console.WriteLine("Product    : " + product);
            Console.WriteLine("Quotient   : " + quotient);
            Console.WriteLine("Remainder  : " + remainder);
        }
    }
}

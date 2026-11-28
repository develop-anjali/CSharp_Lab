using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P7
    {
        static void Main7(string[] args)
        {
            Console.Write("Enter a positive integer: ");
            int num = Convert.ToInt32(Console.ReadLine());

            long factorial = 1;

         
            if (num < 0)
            {
                Console.WriteLine("Factorial is not defined for negative numbers.");
            }
            else
            {
               
                for (int i = 1; i <= num; i++)
                {
                    factorial *= i;
                }

                Console.WriteLine("Factorial of " + num + " = " + factorial);
            }

        }
    }
}

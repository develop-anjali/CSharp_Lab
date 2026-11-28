using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P8
    {
        static void Main8(string[] args)
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            bool isPrime = true;

            
            if (num <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i <= num / 2; i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }

            
            if (isPrime)
            {
                Console.WriteLine(num + " is a Prime Number.");
            }
            else
            {
                Console.WriteLine(num + " is Not a Prime Number.");
            }
        }
    }
}

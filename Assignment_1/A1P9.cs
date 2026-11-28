using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P9
    {
        static void Main9(string[] args)
        {
            Console.Write("Enter an integer: ");
            int num = Convert.ToInt32(Console.ReadLine());

            int originalNum = num;
            int reverse = 0;

           
            while (num > 0)
            {
                int digit = num % 10;
                reverse = reverse * 10 + digit;
                num = num / 10;
            }

           
            if (originalNum == reverse)
            {
                Console.WriteLine(originalNum + " is a Palindrome Number.");
            }
            else
            {
                Console.WriteLine(originalNum + " is Not a Palindrome Number.");
            }
        }
    }
}

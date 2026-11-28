using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Concat
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first string: ");
            string str1 = Console.ReadLine();
            Console.Write("Enter the second string: ");
            string str2 = Console.ReadLine();
            string concatenatedString = str1 + str2;
            Console.WriteLine("Concatenated string: " + concatenatedString);
        }
    }
}

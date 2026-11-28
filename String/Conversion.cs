using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Conversion
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string str = Console.ReadLine();
            string upperCaseString = str.ToUpper();
            string lowerCaseString = str.ToLower();
            Console.WriteLine("Uppercase: " + upperCaseString);
            Console.WriteLine("Lowercase: " + lowerCaseString);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class trim
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string str = Console.ReadLine();
            string trimmedString = str.Trim();
            Console.WriteLine("Trimmed string: " + trimmedString);
        }
    }
}

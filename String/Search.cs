using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Search
    
        static void Main(string[] args)
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();
        Console.Write("Enter a substring to search for: ");
        string substring = Console.ReadLine();
        bool containsSubstring = str.Contains(substring);
        if (containsSubstring)
        {
            Console.WriteLine($"The string contains the substring '{substring}'.");
        }
        else
        {
            Console.WriteLine($"The string does not contain the substring '{substring}'.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class AccessCharacter
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string str = Console.ReadLine();
            Console.Write("Enter the index of the character to access: ");
            int index = Convert.ToInt32(Console.ReadLine());
            if (index >= 0 && index < str.Length)
            {
                char character = str[index];
                Console.WriteLine("Character at index " + index + ": " + character);
            }
            else
            {
                Console.WriteLine("Index out of range.");
            }
        }
    }
}

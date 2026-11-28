using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1
{
    internal class A1P10
    {
        static void Main10(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Check Even/Odd");
                Console.WriteLine("2. Find Largest of Three Numbers");
                Console.WriteLine("3. Calculate Factorial");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter a number: ");
                        int num = Convert.ToInt32(Console.ReadLine());

                        if (num % 2 == 0)
                            Console.WriteLine(num + " is Even.");
                        else
                            Console.WriteLine(num + " is Odd.");
                        break;

                    case 2:
                        Console.Write("Enter first number: ");
                        int a = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter second number: ");
                        int b = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter third number: ");
                        int c = Convert.ToInt32(Console.ReadLine());

                        int largest = a;

                        if (b > largest)
                            largest = b;

                        if (c > largest)
                            largest = c;

                        Console.WriteLine("Largest number is: " + largest);
                        break;

                    case 3:
                        Console.Write("Enter a number: ");
                        int n = Convert.ToInt32(Console.ReadLine());

                        long fact = 1;

                        if (n < 0)
                        {
                            Console.WriteLine("Factorial is not defined for negative numbers.");
                        }
                        else
                        {
                            for (int i = 1; i <= n; i++)
                            {
                                fact *= i;
                            }

                            Console.WriteLine("Factorial of " + n + " is: " + fact);
                        }
                        break;

                    case 4:
                        Console.WriteLine("Exiting the program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

            } while (choice != 4);

            Console.WriteLine("Developed by: Ramendra Singh Sengar(12584200152)");
        }
    }
}

using System;

class SumofDigit
{
    static void Main18()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int sum = 0;

        while (number != 0)
        {
            int digit = number % 10;
            sum = sum + digit;
            number = number / 10;
        }

        Console.WriteLine("Sum of digits = " + sum);
    }
}
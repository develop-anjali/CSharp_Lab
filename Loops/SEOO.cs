using System;

class SEOO
{
    static void Main16()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int even = 0;
        int odd = 0;

        while (number > 0)
        {
            int digit = number % 10;

            if (digit % 2 == 0)
            {
                even++;
            }
            else
            {
                odd++;
            }

            number = number / 10;
        }

        Console.WriteLine("Even digits = " + even);
        Console.WriteLine("Odd digits = " + odd);
    }
}
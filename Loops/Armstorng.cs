using System;

class Armstrong
{
    static void Main1()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int original = number;
        int sum = 0;

        while (number > 0)
        {
            int digit = number % 10;
            sum = sum + (digit * digit * digit);

            number = number / 10;
        }

        if (sum == original)
        {
            Console.WriteLine("Armstrong Number");
        }
        else
        {
            Console.WriteLine("Not Armstrong Number");
        }
    }
}
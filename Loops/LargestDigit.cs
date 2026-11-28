using System;

class LargestDigit
{
    static void Main9()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int largest = 0;

        while (number > 0)
        {
            int digit = number % 10;

            if (digit > largest)
            {
                largest = digit;
            }

            number = number / 10;
        }

        Console.WriteLine("Largest digit = " + largest);
    }
}
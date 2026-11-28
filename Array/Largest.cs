using System;

class Largest
{
    static void Main4()
    {
        int[] numbers = { 25, 10, 45, 30, 15 };
        int largest = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > largest)
            {
                largest = numbers[i];
            }
        }

        Console.WriteLine("Largest = " + largest);
    }
}
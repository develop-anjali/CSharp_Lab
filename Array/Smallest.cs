using System;

class Smallest
{
    static void Main7()
    {
        int[] numbers = { 25, 10, 45, 30, 15 };
        int smallest = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < smallest)
            {
                smallest = numbers[i];
            }
        }

        Console.WriteLine("Smallest = " + smallest);
    }
}
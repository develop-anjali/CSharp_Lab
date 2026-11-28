using System;

class Largestin2D
{
    static void Main5()
    {
        int[,] arr =
        {
            { 10, 50 },
            { 30, 20 }
        };

        int largest = arr[0, 0];

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                if (arr[i, j] > largest)
                    largest = arr[i, j];
            }
        }

        Console.WriteLine("Largest = " + largest);
    }
}
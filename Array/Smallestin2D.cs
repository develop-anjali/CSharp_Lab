using System;

class Smallestin2D
{
    static void Main8()
    {
        int[,] arr =
        {
            { 10, 50 },
            { 30, 5 }
        };

        int smallest = arr[0, 0];

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                if (arr[i, j] < smallest)
                    smallest = arr[i, j];
            }
        }

        Console.WriteLine("Smallest = " + smallest);
    }
}
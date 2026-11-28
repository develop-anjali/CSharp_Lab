using System;

class SOAEE
{
    static void Main10()
    {
        int[,] arr =
        {
            { 10, 20 },
            { 30, 40 }
        };

        int sum = 0;

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                sum += arr[i, j];
            }
        }

        Console.WriteLine("Sum = " + sum);
    }
}
using System;

class print
{
    static void Main6()
    {
        int[,] arr =
        {
            { 10, 20, 30 },
            { 40, 50, 60 }
        };

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(arr[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}
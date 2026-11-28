using System;

class DisplayJaggedArray
{
    static void Main1()
    {
        
        int[][] arr = new int[3][];
        
        arr[0] = new int[] { 10, 20 };
        arr[1] = new int[] { 30, 40, 50 };
        arr[2] = new int[] { 60, 70, 80, 90 };

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + " ");
            }

            Console.WriteLine();
        }
    }
}
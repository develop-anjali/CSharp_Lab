using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_Array
{
    internal class LargestElement
    {
        static void Main3(string[] args)
        {
            int[][] arr = new int[3][];
            arr[0] = new int[] { 10, 20 };
            arr[1] = new int[] { 30, 40, 50 };
            arr[2] = new int[] { 60, 70, 80, 90 };
            int largest = arr[0][0];
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] > largest)
                    {
                        largest = arr[i][j];
                    }
                }
            }
            Console.WriteLine("Largest element in the jagged array: " + largest);
        }
    }
}

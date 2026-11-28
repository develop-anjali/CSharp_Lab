using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_Array
{
    internal class SearchElement
    {
        static void Main6(string[] args)
        {
            int[][] arr = new int[3][];
            arr[0] = new int[] { 10, 20 };
            arr[1] = new int[] { 30, 40, 50 };
            arr[2] = new int[] { 60, 70, 80, 90 };
            Console.Write("Enter the element to search: ");
            int searchElement = Convert.ToInt32(Console.ReadLine());
            bool found = false;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] == searchElement)
                    {
                        found = true;
                        break;
                    }
                }
                if (found)
                {
                    break;
                }
            }
            if (found)
            {
                Console.WriteLine("Element " + searchElement + " found in the jagged array.");
            }
            else
            {
                Console.WriteLine("Element " + searchElement + " not found in the jagged array.");
            }
        }
    }
}

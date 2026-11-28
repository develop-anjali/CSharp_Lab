using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_Array
{
    internal class Percentage
    {
        static void Main(string[] args)
        {
            int[][] marks = new int[3][];
            marks[0] = new int[] { 85, 90 };
            marks[1] = new int[] { 92 }; 
            marks[2] = new int[] { 75, 80, 70 }; 
            for (int i = 0; i < marks.Length; i++)
            {
                int totalMarks = 0;
                for (int j = 0; j < marks[i].Length; j++)
                {
                    totalMarks += marks[i][j];
                }
                double percentage = (double)totalMarks / marks[i].Length;
                Console.WriteLine("Percentage of Student " + (i + 1) + ": " + percentage + "%");
            }
        }
    }
}

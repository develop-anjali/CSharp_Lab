using System;

class EOO
{
    static void Main3()
    {
        int[] arr = { 10, 15, 20, 25, 30, 35 };
        int even = 0, odd = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0)
                even++;
            else
                odd++;
        }

        Console.WriteLine("Even numbers = " + even);
        Console.WriteLine("Odd numbers = " + odd);
    }
}
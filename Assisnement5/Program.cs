
using System;
using System.Threading;

class Program
{
 
    static void PrintPrime()
    {
        int count = 0;
        int num = 2;

        Console.WriteLine("Thread 1: Prime Numbers");

        while (count < 10)
        {
            bool isPrime = true;

            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (isPrime)
            {
                Console.Write(num + " ");
                count++;
            }

            num++;
        }

        Console.WriteLine();
    }

    // Thread 2: Print Fibonacci Series
    static void PrintFibonacci()
    {
        int a = 1, b = 1;

        Console.WriteLine("Thread 2: Fibonacci Series");

        for (int i = 0; i < 10; i++)
        {
            Console.Write(a + " ");

            int c = a + b;
            a = b;
            b = c;
        }

        Console.WriteLine();
    }

    static void Main()
    {
        Thread t1 = new Thread(PrintPrime);
        Thread t2 = new Thread(PrintFibonacci);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("Both threads completed.");
    }
}

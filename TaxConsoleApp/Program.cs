using System;
using TaxLibrary;

namespace TaxConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            TaxCalculator calculator = new TaxCalculator();

            decimal income = 1200000m;

            decimal oldTax =
                calculator.CalculateOldRegimeTax(income);

            decimal newTax =
                calculator.CalculateNewRegimeTax(income);

            Console.WriteLine("Annual Taxable Income: " + income);
            Console.WriteLine("Old Regime Tax: " + oldTax);
            Console.WriteLine("New Regime Tax: " + newTax);

            Console.ReadKey();
        }
    }
}
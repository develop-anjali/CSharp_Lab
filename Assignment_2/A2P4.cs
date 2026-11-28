using System;

class Temperature
{
    
    private double celsius;

    public double Celsius
    {
        get
        {
            return celsius;
        }
        set
        {
            if (value >= -273.15)
            {
                celsius = value;
            }
            else
            {
                Console.WriteLine("Invalid temperature. Celsius cannot be below -273.15°C.");
            }
        }
    }

    public double Fahrenheit
    {
        get
        {
            return (Celsius * 9 / 5) + 32;
        }
    }
}

class A2P4
{
    static void Main()
    {
        Temperature temp = new Temperature();

        temp.Celsius = 25;

        Console.WriteLine("Temperature in Celsius: " + temp.Celsius + "°C");
        Console.WriteLine("Temperature in Fahrenheit: " + temp.Fahrenheit + "°F");
    }
}
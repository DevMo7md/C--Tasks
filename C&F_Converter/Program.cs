using System;
namespace CFconverter
{
    public static class Program
    {
        public static void Main()
        {
            Console.Write("Inter The Temperature in Celsius: ");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Temperature in Celsius: {0}", celsius);
            Console.WriteLine("Temperature in Fahrenheit: {0}", fahrenheit);

        }
    }
}
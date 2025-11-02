using System;

namespace AverageCalculator
{
    public static class Program
    {
        static void Main()
        {
            double num1, num2, num3, average;
            Console.Write("Enter the first number: ");
            num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter the second number: ");
            num2 = double.Parse(Console.ReadLine());
            Console.Write("Enter the third number: ");
            num3 = double.Parse(Console.ReadLine());
            average = (num1 + num2 + num3) / 3;
            Console.WriteLine("---------------------------");
            Console.WriteLine("The average is: " + average);
        }
    }
}
// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

namespace RectangleAreaCircumference
{
    public class CalculateRectangle

    {
        public static void Main()
        {
            Console.WriteLine("Select number's unit: cm or m ");

            Console.WriteLine("1) cm \n 2) m");
            Console.Write("Select unit : ");
            string unit = Console.ReadLine();


            Console.Write("Input Length : ");

            float first_num = float.Parse(Console.ReadLine());

            Console.Write("Input Width :  ");

            float second_num = float.Parse(Console.ReadLine());


            float rectangle_area = first_num * second_num;

            float rectangle_circum = 2 * (first_num + second_num);

            Console.WriteLine("------------------------------------------");
            if (unit == "1" || unit.ToLower() == "cm")
            {
                Console.WriteLine("rectangle area: " + rectangle_area + " cm²");
                Console.WriteLine("rectangle circumference: " + rectangle_circum + " cm");

            }
            else if (unit == "2" || unit.ToLower() == "m")
            {
                Console.WriteLine("rectangle area: " + rectangle_area + " m²");
                Console.WriteLine("rectangle circumference: " + rectangle_circum + " m");

            }
            else
            {
                Console.WriteLine("Invalid selection. Defaulting to cm.");
                unit = "cm";
                Console.WriteLine("rectangle area: " + rectangle_area + " cm²");
                Console.WriteLine("rectangle circumference: " + rectangle_circum + " cm");

            }
            Console.WriteLine("------------------------------------------");
        }
    }
}
using System;
namespace Test
{
    public static class Program
    {
        public static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int x = 0;
            Console.WriteLine(x);
            switch (n)
            {

                default:
                    x = 10;

                case 0:
                    x = 1;
                    break;
                case 1:
                    x = 3;
                    break;

            }
            Console.Write(x);
        }
        
    }
}
using System;

namespace Average
{
    public static class GetAverage
    {
        public static void Main()
        {
            int num = 0;
            int counter = 0;
            double sum = 0;
            double avg = 0;
            Console.Write("inter a number (if you want end input 9999) : ");
            num = int.Parse(Console.ReadLine());

            while (num != 9999)
            {
                counter++;
                sum += num;
                Console.WriteLine("{0} , {1}", sum, counter);
                Console.Write("inter a number (if you want end input 9999) : ");
                num = int.Parse(Console.ReadLine());

            }
            avg = sum / counter;
            Console.WriteLine(avg);
        }
    }
}

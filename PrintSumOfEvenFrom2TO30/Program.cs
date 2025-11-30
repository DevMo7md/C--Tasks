using System;

namespace SumOfEven
{
    public static class Evens
    {
        public static void Main()
        {
            int sum = 0;
            for (int i = 2; i <= 30;)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
                i++;
            }
            Console.WriteLine(sum);
        }
    }
}

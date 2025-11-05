using System;
namespace fråga_nivå2_3
{
    class Program
    {
        static void Main (string[] args)
        {
            for (int i = 0; i <=100; i++)
            {
                int y = i % 3;
                int x = i % 5;
                if (y == 0 && x == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (y== 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (x == 0) 
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }

            }
        }
    }
}
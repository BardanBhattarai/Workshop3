using System;

namespace Workshop3
{
    class LoopExamples
    {
        public static void RunLoops()
        {
            // For loop - Sum from 1 to N
            Console.Write("Enter a number N: ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Sum from 1 to {N} = {sum}");

            // While loop - Print numbers 1 to 20
            Console.WriteLine("Printing numbers 1 to 20 (skip multiples of 4, stop at 15):");
            int num = 1;
            while (num <= 20)
            {
                if (num == 15)
                    break;
                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }
                Console.Write($"{num} ");
                num++;
            }
            Console.WriteLine();

            // Foreach loop - Sum of array elements
            int[] numbers = { 1, 2, 3, 4, 5 };
            int total = 0;
            foreach (int n in numbers)
            {
                total += n;
            }
            Console.WriteLine($"Sum of array elements = {total}");
        }
    }
}

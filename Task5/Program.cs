using System;

namespace LoopTask5
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Part 1: Sum from 1 to N ---
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Sum from 1 to {N} = {sum}");

            // --- Part 2: Print numbers 1–20 using while loop ---
            Console.WriteLine("\nNumbers from 1 to 20 (skipping multiples of 4, stop at 15):");

            int num = 1;
            while (num <= 20)
            {
                if (num == 15)
                    break; // stop when number is 15

                if (num % 4 == 0)
                {
                    num++;
                    continue; // skip multiples of 4
                }

                Console.WriteLine(num);
                num++;
            }

            // --- Part 3: Sum of array elements using foreach loop ---
            int[] numbers = { 2, 4, 6, 8, 10 };
            int total = 0;

            foreach (int value in numbers)
            {
                total += value;
            }

            Console.WriteLine($"\nSum of array elements = {total}");
        }
    }
}

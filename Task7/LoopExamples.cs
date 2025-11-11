using System;

namespace workshop3
{
    internal class LoopExamples
    {
        // 1️⃣  For loop – Sum from 1 to N
        public void SumFromOneToN()
        {
            Console.Write("Enter a number (N): ");
            int n = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Sum from 1 to {n}: {sum}");
        }

        // 2️⃣  While loop – Skip multiples of 4 and stop at 15
        public void WhileLoopExample()
        {
            int num = 1;
            while (num <= 20)
            {
                if (num % 4 == 0)
                {
                    num++;
                    continue; // skip multiples of 4
                }

                if (num == 15)
                    break; // stop when 15

                Console.WriteLine(num);
                num++;
            }
        }

        // 3️⃣  Foreach loop – Sum of array elements
        public void SumArrayElements()
        {
            int[] numbers = { 2, 4, 6, 8, 10 };
            int total = 0;

            foreach (int num in numbers)
            {
                total += num;
            }

            Console.WriteLine("Sum of array elements: " + total);
        }
    }
}

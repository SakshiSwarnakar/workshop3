using System;

namespace workshop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 👇 comment out or remove the old Operator code
            // Operator op = new Operator();
            // op.Add(10, 5);
            // op.Subtract(10, 5);
            // op.Multiply(10, 5);
            // op.Divide(10, 5);
            // op.OddEvenFinder(7);

            // ✅ Task 3: If–Else–If Example
            IfElseExample example = new IfElseExample();
            example.CheckAge();

            Console.ReadLine(); // keeps window open
        }
    }
}

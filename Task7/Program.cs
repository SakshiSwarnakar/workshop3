using System;

namespace workshop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ✅ Task 5: Loops
            LoopExamples loops = new LoopExamples();

            loops.SumFromOneToN();
            loops.WhileLoopExample();
            loops.SumArrayElements();

            Console.ReadLine();
        }
    }
}

using System;

namespace workshop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ✅ Task 6: Try–Catch–Finally
            ExceptionHandling ex = new ExceptionHandling();

            ex.ConvertNumber();     // handles number input
            ex.PasswordCheck();     // handles password validation

            Console.ReadLine();
        }
    }
}

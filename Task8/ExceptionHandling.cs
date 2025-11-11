using System;

namespace workshop3
{
    internal class ExceptionHandling
    {
        // 1️⃣  Handle invalid number input
        public void ConvertNumber()
        {
            try
            {
                Console.Write("Enter a number: ");
                int num = int.Parse(Console.ReadLine());
                Console.WriteLine("You entered: " + num);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }
        }

        // 2️⃣  Check password length with throw
        public void PasswordCheck()
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            try
            {
                if (password.Length < 6)
                    throw new Exception("Password must be at least 6 characters.");
                Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

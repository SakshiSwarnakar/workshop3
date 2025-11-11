using System;

namespace workshop3
{
    internal class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            // Using Ternary Operator
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Using Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available (using ??)");

            // Using Null-Coalescing Assignment Operator (??=)
            username ??= "GuestUser";
            Console.WriteLine("Updated username: " + username);
        }
    }
}

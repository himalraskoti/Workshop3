using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace NullTask2
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            // Step 1: Declare a string variable and assign null
            string username = null;

            // Step 2: Use the Ternary Operator (? :) to check for null
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Step 3: Perform the same check using Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available");

            // Step 4: Use Null-Coalescing Assignment Operator (??=)
            username ??= "GuestUser"; // assigns "GuestUser" if username is null

            // Step 5: Print the updated value of username
            Console.WriteLine($"Updated Username: {username}");
        }
    }
}
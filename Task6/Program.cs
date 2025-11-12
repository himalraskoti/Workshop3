using System;

namespace CombinedExceptionExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1. Number Conversion Check");
            Console.WriteLine("2. Password Validation");
            Console.Write("Enter your choice (1 or 2): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    NumberConversion();
                    break;

                case 2:
                    PasswordValidation();
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }

        // ---------- Method 1: Number conversion with try-catch-finally ----------
        static void NumberConversion()
        {
            try
            {
                Console.Write("Enter a number: ");
                string input = Console.ReadLine();
                int number = Convert.ToInt32(input);
                Console.WriteLine($"You entered: {number}");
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

        // ---------- Method 2: Password validation with throw ----------
        static void PasswordValidation()
        {
            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (password.Length < 6)
                {
                    throw new Exception("Password must be at least 6 characters.");
                }

                Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

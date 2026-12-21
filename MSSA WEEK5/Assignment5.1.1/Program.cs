using System;

namespace PalindromeNumber
{
    class Program
    {
        public static bool IsPalindrome(int x)
        {
            // Negative numbers not palindromes
            if (x < 0)
            {
                return false;
            }

            int original = x;
            long reversed = 0;

         while (x > 0)
            {
                int digit = x % 10;

                reversed = reversed * 10 + digit;

                x = x / 10;
            }

            // Compare original and reversed numbers
            return original == reversed;
        }

        static void Main(string[] args)
        {
            Console.Write("Enter an integer: ");

            if (int.TryParse(Console.ReadLine(), out int x))
            {
                bool result = IsPalindrome(x);

                Console.WriteLine(result.ToString().ToLower());
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}

/*Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome.*/



using System;

class Program
{
    static bool IsPalindrome(string s, int left, int right)
    {
        // Base case
        if (left >= right)
        {
            return true;
        }

      
        if (s[left] != s[right])
        {
            return false;
        }

        // Recursive case
        return IsPalindrome(s, left + 1, right - 1);
    }

    static void Main(string[] args)
    {
        Console.Write("Input a string: ");
        string s = Console.ReadLine();

        if (IsPalindrome(s, 0, s.Length - 1))
        {
            Console.WriteLine("This string is Palindrome.");
        }
        else
        {
            Console.WriteLine("This string is not Palindrome.");
        }
    }
}

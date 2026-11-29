/*Sum digits in string

Given a string, write a method which returns sum of all digits in that string. Assume that string contains only single digits.

Expected input and output

SumDigitsInString("1q2w3e") → 6 SumDigitsInString("L0r3m.1p5um") → 9

SumDigitsInString("") → 0*/
using System;


class program
{

    
    
    static void Main(string[] args)
    {
        Console.WriteLine(SumDigitsInString("1q2w3e")); // Output: 6
        Console.WriteLine(SumDigitsInString("L0r3m.1p5um")); // Output: 9
        Console.WriteLine(SumDigitsInString("")); // Output: 0
    }



static int SumDigitsInString(string input)
{
    int sum = 0;
    foreach (char c in input)
    {
        if (char.IsDigit(c))
        {
            sum += c - '0'; // Convert char digit to int
        }
    }
    return sum;
}




}

using System;

class Program
{
    static int SumOfDigits(int number)
    {
        int sum = 0;

        while (number != 0)
        {
            int digit = number % 10;
            sum = sum + Math.Abs(digit);
            number = number / 10;
        }

        return sum;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int result = SumOfDigits(number);

        Console.WriteLine($"The sum of the digits of the number {number} is : {result}");
    }
}

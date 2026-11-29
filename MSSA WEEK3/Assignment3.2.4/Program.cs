using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the First number: ");
        int first = int.Parse(Console.ReadLine()!);

        Console.Write("Enter the Second number: ");
        int second = int.Parse(Console.ReadLine()!);

        Console.Write("Enter the third number: ");
        int third = int.Parse(Console.ReadLine()!);

        Console.Write("Enter the fourth number: ");
        int fourth = int.Parse(Console.ReadLine()!);

        CalculateTotalAndAverage(
            out long total, out double average, first, second, third, fourth);

        Console.WriteLine($"The average of {first} , {second} , {third} , {fourth} is: {average:F2}");
        Console.WriteLine($"The total is {total}");
    }

    static void CalculateTotalAndAverage(
        out long total, out double average, params int[] numbers)
    {
        total = 0;

        foreach (int number in numbers)
        {
            total += number;
        }

        average = (double)total / numbers.Length;
    }
}

using System;

Console.Write("Enter a number: ");
if (!int.TryParse(Console.ReadLine(), out int number))
{
    Console.WriteLine("Please enter a whole number.");
    return;
}

Console.Write("Enter the desired width: ");
if (!int.TryParse(Console.ReadLine(), out int width) || width < 1)
{
    Console.WriteLine("Please enter a positive whole number for the width.");
    return;
}

for (int repetitions = width; repetitions >= 1; repetitions--)
{
    for (int count = 0; count < repetitions; count++)
    {
        Console.Write(number);
    }

    Console.WriteLine();
}

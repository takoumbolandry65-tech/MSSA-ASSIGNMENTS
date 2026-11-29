using System;

int[] numbers = { 0, 2, 1, 1, 9, 1, 1 };

ReplaceFirstPair(numbers);

Console.WriteLine($"[{string.Join(",", numbers)}]");

static void ReplaceFirstPair(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        if (numbers[i] == 1 && numbers[i + 1] == 1)
        {
            numbers[i] = 0;
            numbers[i + 1] = 0;
            return;
        }
    }
}

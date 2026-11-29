using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(Search(new int[] { 1, 5, 3 }, 5)); 
        Console.WriteLine(Search(new int[] { 9, 8, 3 }, 3)); 
        Console.WriteLine(Search(new int[] { 1, 2, 3 }, 4)); 
    }

    static int Search(int[] numbers, int item)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == item)
            {
                return i;
            }
        }

        return -1;
    }
}

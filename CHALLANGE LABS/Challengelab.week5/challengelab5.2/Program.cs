using System;

class Program
{
    static int MissingNumber(int[] nums)
    {
        int n = nums.Length;

        long expectedSum = (long)n * (n + 1L) / 2;

        long actualSum = 0;

        foreach (int num in nums)
        {
            actualSum += num;
        }

        return (int)(expectedSum - actualSum);
    }

    static void Main(string[] args)
    {
        int[] nums = { 3, 0, 1 };

        Console.WriteLine("The missing number is: " + MissingNumber(nums));
    }
}

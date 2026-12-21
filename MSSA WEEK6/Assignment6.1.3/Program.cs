using System;

class Program
{
    public static void MoveZeroes(int[] nums)
    {
        int j = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                // Swap elements
                int temp = nums[i];
                nums[i] = nums[j];
                nums[j] = temp;

                j++;
            }
        }
    }

    static void Main(string[] args)
    {
        int[] nums = { 0, 1, 0, 3, 12 };

        Console.WriteLine("Original array:");
        Console.WriteLine(string.Join(", ", nums));

        MoveZeroes(nums);

        Console.WriteLine("Modified array:");
        Console.WriteLine(string.Join(", ", nums));
    }
}

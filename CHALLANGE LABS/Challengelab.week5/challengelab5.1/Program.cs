/*Given a non-empty array of integers nums, every element appears twice except for one. Find that single one.
Example 1:
Input: nums = [2,2,1]
Output: 1
Example 2:
Input: nums = [4,1,2,1,2]
Output: 4
Example 3:
Input: nums = [1]
Output: 1*/
using System;
class Program
{
    static int SingleNumber(int[] nums)
    {
        int result = 0;

        foreach (int num in nums)
        {
            result ^= num; // XOR operation
        }

        return result;
    }

    static void Main(string[] args)
    {
        int[] nums = { 4, 1, 2, 1, 2 };

        Console.WriteLine("The single number is: " + SingleNumber(nums));
    }
}
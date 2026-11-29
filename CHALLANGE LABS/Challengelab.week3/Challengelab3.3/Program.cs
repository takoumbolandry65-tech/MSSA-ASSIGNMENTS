/* Given an array of integers nums and an integer target, 
return indices of the two numbers such that they add up to target.

You may assume that each input would have exactly one solution, 
and you may not use the same element twice.

Input: nums = [2,7,11,15], target = 9

Output: [0,1]

Explanation: Because nums[0] + nums[1] == 9, we return [0, 1].*/
using System;
using System.Collections.Generic;

int[] nums = { 2, 7, 11, 15 };
int target = 9;

int[] indices = TwoSum(nums, target);
Console.WriteLine($"[{indices[0]}, {indices[1]}]");  // [0, 1]

static int[] TwoSum(int[] nums, int target)
{
    var previousIndices = new Dictionary<long, int>();

    for (int currentIndex = 0; currentIndex < nums.Length; currentIndex++)
    {
        int currentNumber = nums[currentIndex];
        long neededNumber = (long)target - currentNumber;

        if (previousIndices.TryGetValue(neededNumber, out int previousIndex))
        {
            return new int[] { previousIndex, currentIndex };
        }

        previousIndices[currentNumber] = currentIndex;
    }

    throw new InvalidOperationException("No pair adds up to the target.");
}
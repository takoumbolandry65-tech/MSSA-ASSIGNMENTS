using System;
using System.Collections.Generic;

class Program
{
    static bool ContainsDuplicate(int[] nums)
    {
        HashSet<int> seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (seen.Contains(num))
            {
                return true;
            }

            seen.Add(num);
        }

        return false;
    }

    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 3, 1 };

        Console.WriteLine(ContainsDuplicate(nums));
    }
}

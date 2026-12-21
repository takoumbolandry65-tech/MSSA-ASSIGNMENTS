using System;

class Program
{
    public static int[] ProductExceptSelf(int[] nums)
    {
        int n = nums.Length;
        int[] answer = new int[n];

        int prefix = 1;
        int suffix = 1;

        // Calculate prefix products
        for (int i = 0; i < n; i++)
        {
            answer[i] = prefix;
            prefix = prefix * nums[i];
        }

        // Calculate suffix products
        for (int i = n - 1; i >= 0; i--)
        {
            answer[i] = answer[i] * suffix;
            suffix = suffix * nums[i];
        }

        return answer;
    }

static void Main(string[] args)
    {
        int[] nums1 = { 1, 2, 3, 4 };
        int[] nums2 = { -1, 1, 0, -3, 3 };

        int[] result1 = ProductExceptSelf(nums1);
        int[] result2 = ProductExceptSelf(nums2);

        Console.WriteLine("Example 1:");
        Console.WriteLine(string.Join(", ", result1));

        Console.WriteLine("Example 2:");
        Console.WriteLine(string.Join(", ", result2));
    }
}
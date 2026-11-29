/*Write a function that reverses a string. 
The input string is given as an array of characters s.
You must do this by modifying the input array in-place. (Problem 344 in leetcode)
Example 1:
Input: s = ["h","e","l","l","o"]

Output: ["o","l","l","e","h"]

Example 2:

Input: s = ["H","a","n","n","a","h"]

Output: ["h","a","n","n","a","H"]*/
class Program
{
    public static void ReverseString(char[] p)
    {
        int left = 0;
        int right = p.Length - 1;

        while (left < right)
        {
            // Swap characters at left and right indices
            char temp = p[left];
            p[left] = p[right];
            p[right] = temp;

            // Move towards the middle
        left++;
        right--;
        }
    }

    static void Main(string[] args)
    {
        char[] input1 = { 'h', 'e', 'l', 'l', 'o' };
        ReverseString(input1);
        Console.WriteLine($"Reversed string: [{string.Join(", ", input1)}]");

        char[] input2 = { 'H', 'a', 'n', 'n', 'a', 'h' };
        ReverseString(input2);
        Console.WriteLine($"Reversed string: [{string.Join(", ", input2)}]");
    }
}
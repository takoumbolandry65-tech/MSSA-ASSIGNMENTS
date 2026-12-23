/*Given a string s, reverse only all the vowels in the string and return it.
The vowels are 'a', 'e', 'i', 'o', and 'u', and they can appear in both lower and upper cases, more than once.

Example 1:

Input: s = "hello"

Output: "holle"

Example 2:

Input: s = "avacado"

Output: "ovacada"

Example 3: “intelligent”-à   i , e, i, e

Output: entillegint*/

class Program
{
    static string ReverseVowels(string s)
    {
        char[] chars = s.ToCharArray();
        int left = 0;
        int right = chars.Length - 1;

        while (left < right)
        {
            while (left < right && !IsVowel(chars[left]))
            {
                left++;
            }

            while (left < right && !IsVowel(chars[right]))
            {
                right--;
            }

            if (left < right)
            {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;

                left++;
                right--;
            }
        }

        return new string(chars);
    }

    static bool IsVowel(char c)
    {
        return "aeiouAEIOU".IndexOf(c) >= 0;
    }

    static void Main(string[] args)
    {
        Console.Write("Please enter a string: ");
        string input = Console.ReadLine();

        string reversedVowelsString = ReverseVowels(input);
        Console.WriteLine("String with reversed vowels are : " + reversedVowelsString);
    }
}
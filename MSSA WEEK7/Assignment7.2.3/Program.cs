/* Given two strings s and t, return true if t is an anagram of s, and false otherwise.

An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, typically using all the original letters exactly once.

Example 1:

Input: s = "anagram", t = "nagaram"

Output: true

Example 2:

Input: s = "rat", t = "car"

Output: false*/
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static bool IsAnagram(string p, string t)
    {
        if (p.Length != t.Length)
        {
            return false;
        }

        var charCount = new Dictionary<char, int>();

        foreach (char c in p)
        {
            if (charCount.ContainsKey(c))
            {
                charCount[c]++;
            }
            else
            {
                charCount[c] = 1;
            }
        }

        foreach (char c in t)
        {
    if (!charCount.ContainsKey(c))
            {
                return false;
            }

            charCount[c]--;

    if (charCount[c] < 0)
            {
                return false;
            }
        }

        return true;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter the first string: ");
        string p = Console.ReadLine();

        Console.Write("Enter the second string: ");
        string t = Console.ReadLine();

        bool isAnagram = IsAnagram(p, t);
        Console.WriteLine("Is the second string an anagram of the first? " + isAnagram);
    }
}
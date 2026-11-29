using System;

Console.Write("Please input a string : ");
string input = Console.ReadLine() ?? "";

int spaceCount = CountSpaces(input);
Console.WriteLine($"\"{input}\" contains {spaceCount} spaces");

static int CountSpaces(string text)
{
    int count = 0;

    foreach (char character in text)
    {
        if (character == ' ')
        {
            count++;
        }
    }

    return count;
}

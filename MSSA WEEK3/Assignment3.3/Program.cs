Console.WriteLine("Please input a string: ");
string input = Console.ReadLine() ?? "";


int spaces = CountSpaces(input);
Console.WriteLine($"The number of spaces in the string is: {spaces}");


static int CountSpaces(string str)
{
    int count = 0;
    foreach (char c in str)
    {
        if (c == ' ')
        {
            count++;
        }
    }
    return count;
}



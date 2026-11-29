using System;

Console.WriteLine(MinLength("ABFCACDB")); 
Console.WriteLine(MinLength("ACBBD"));     

static int MinLength(string s)
{
    int previousLength;

    do
    {
        previousLength = s.Length;
        s = s.Replace("AB", "").Replace("CD", "");
    }
    while (s.Length < previousLength);

    return s.Length;
}
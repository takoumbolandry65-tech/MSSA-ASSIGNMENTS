
using System;

Console.WriteLine(IfYearIsLeap(2016)); 
Console.WriteLine(IfYearIsLeap(2018)); 


static bool IfYearIsLeap(int year)
{
    if (year % 400 == 0)
    {
        return true;
    }

    if (year % 100 == 0)
    {
        return false;
    }

    return year % 4 == 0;
}

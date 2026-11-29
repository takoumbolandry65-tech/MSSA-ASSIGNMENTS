/*If number contains 3

Write a method that checks if given number (positive
integer) contains digit 3. Do not convert number to other
type. Do not use built-in functions like Contains(),
StartsWith(), etc.

Expected input and output

IfNumberContains3(7201432) > true IfNumberContains3(87501)
+ false*/
class Program
{

static bool IfNumberContains3(int number)
{
    while(number > 0)
    {
        int lastdigit = number % 10; 
        if (lastdigit == 3)
        {
            return true; 
        }
        number = number /10;
    }
    return false;
}



    static void Main(string[] args)
    {
        Console.WriteLine(IfNumberContains3(7201432)); // Output: true
        Console.WriteLine(IfNumberContains3(875031)); // Output: false
    }
}

/*Divisible by 2 or 3

Given two integers, write a method that returns their
multiplication if they are both divisible by 2 or 3,
otherwise returns their sum.

Expected input and output

DivisibleBy20r3(15, 30) + 450 DivisibleBy20r3(2, 90) + 180
DivisibleBy20r3(7, 12) + 19*/


class Program
{
    static int DivisibleBy2Or3(int num1, int num2)
    {
        if ((num1 % 2 == 0 || num1 % 3 == 0) && (num2 % 2 == 0 || num2 % 3 == 0))
        {
            return num1 * num2; 
        }
        else
        {
            return num1 + num2; 
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine(DivisibleBy2Or3(15, 30)); 
        Console.WriteLine(DivisibleBy2Or3(2, 90));  
        Console.WriteLine(DivisibleBy2Or3(7, 12)); 
    }
}

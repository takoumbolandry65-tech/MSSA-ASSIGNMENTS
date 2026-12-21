/*Write a program in C# Sharp to print numbers from n to 1 using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
10 9 8 7 6 5 4 3 2 1*/
class Program
{
    static void PrintNumbers(int current, int n)
    {
       
        if (current > n)
        {
            return;
        }

        Console.Write(current + " ");

        // Recursive case
        PrintNumbers(current + 1, n);
    }

    static void Main(string[] args)
    {
        Console.Write("How many numbers to print: ");
        int n = Convert.ToInt32(Console.ReadLine());

        PrintNumbers(1, n);
    }
}
/* Write a C# Sharp program to find the sum of first 10 natural numbers.
Expected Output :
The first 10 natural number is :
1 2 3 4 5 6 7 8 9 10
The Sum is : 55

*/
int sum = 0;
int i = 1;

Console.WriteLine("The first natural numbers: ");

while ( i <= 10)
{
    Console.Write($"{i}");
    sum = sum + i;
    i++;
}
Console.WriteLine();
Console.WriteLine($"THE SUM: {sum} ");
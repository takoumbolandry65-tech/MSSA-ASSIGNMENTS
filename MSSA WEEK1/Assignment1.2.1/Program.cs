/* Write a C# Sharp program to accept two integers and check whether they are equal or not.
Test Data :
Input 1st number: 5
Input 2nd number: 5
Expected Output :
5 and 5 are equal
Test Data :
Input 1st number: 5
Input 2nd number: 15
Expected Output :
5 and 15 are not equal */


Console.WriteLine("Please enter the first integer : ");
int number1 = int.Parse(Console.ReadLine());

Console.WriteLine("Please enter the Second integer: ");
int number2 = int.Parse(Console.ReadLine());

if (number1 == number2)
{
    Console.WriteLine("They are equal");
}
else
{
    Console.WriteLine("They are not equal");
}
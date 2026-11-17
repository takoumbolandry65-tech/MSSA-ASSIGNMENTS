/* Write a C# program to print the result of dividing two numbers. 
Print the quotient and remainder as well. Get the input from the user */

 Console.WriteLine("Please enter the first number: ");
 int num1 = int.Parse(Console.ReadLine());


 Console.WriteLine("Please enter the Second number: ");
 int num2 = int.Parse(Console.ReadLine());


 if (num2 != 0)
{
    int dividor = num1 / num2;
    int quotient = num1 % num2;

    Console.WriteLine($"The division of the two numbers are: {dividor}");
    Console.WriteLine($"The quotient of the two numbers are: {quotient}");
}
else
{
    Console.WriteLine("Its not divisible by zero");
}
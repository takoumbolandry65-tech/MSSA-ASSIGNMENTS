/*Write a program in C# to read n number of values in an array and display it in reverse order.
Test Data :
Input the number of elements to store in the array :3
Input 3 number of elements in the array :
element - 0 : 2
element - 1 : 5
element - 2 : 7
Expected Output:
The values store into the array are:
2 5 7
The values store into the array in reverse are :
7 5 2*/



Console.Write("Input the number of elements to store in the array: ");
int n = int.Parse(Console.ReadLine());

int[] numbers = new int[n];

Console.WriteLine($"Input {n} number of elements in the array:");

// Read elements into the array
for (int i = 0; i < n; i++)
{
    Console.Write($"element - {i} : ");
    numbers[i] = int.Parse(Console.ReadLine());
}

// Display original array
Console.WriteLine("The values stored into the array are:");

for (int i = 0; i < n; i++)
{
    Console.Write(numbers[i] + " ");
}

// Display array in reverse order
Console.WriteLine("The values stored into the array in reverse are:");

for (int i = n - 1; i >= 0; i--)
{
    Console.Write(numbers[i] + " ");
}

Console.WriteLine();

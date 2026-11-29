/*1. Write a program in C# Sharp to find the sum of all array elements.

Test Data :Input the number of elements to be stored in the array :3

Input 3 elements in the array :

element - 0 : 2

element - 1 : 5

element - 2 : 8

Expected Output :

Sum of all elements stored in the array is : 15*/


Console.WriteLine("Please enter the number of elements in the array: ");
int size = int.Parse(Console.ReadLine()??"0");

int [] num = new int[size];

int sum = 0;


Console.WriteLine($"Please enter {size} elements in the array :");

for (int i = 0; i < size; i++)
{
    Console.WriteLine($"element - {i} : ");
    num[i] = int.Parse(Console.ReadLine()??"0");
    sum += num[i];
}
Console.WriteLine($"The Sum of all elements stored in the array is : {sum}");

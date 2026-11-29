/*Write a program in C# Sharp for addition of two Matrices of same size.
Test Data :
Input the size of the square matrix (less than 5): 2
Input elements in the first matrix :
element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4
Input elements in the second matrix :
element - [0],[0] : 5
element - [0],[1] : 6
element - [1],[0] : 7
element - [1],[1] : 8
Expected Output:
The First matrix is:1 2

3 4
The Second matrix is :
5 6
7 8
The Addition of two matrix is :
6 8
10 12*/






Console.WriteLine("Please enter the size of the square matrix (less than 5):");
int size = int.Parse(Console.ReadLine());


if (size < 1 || size >= 5)
{
    Console.WriteLine("Invalid size. Please enter a number between 1 and 4.");
}
 int[,] firstmatrix = new int[size, size];
int[,] secondmatrix = new int[size, size];
int[,] sumMatrix = new int[size, size];

Console.WriteLine("Input elements in the first matrix:"); 
for (int i = 0; i < size ; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write($"element - [{i}],[{j}] : ");
        firstmatrix[i, j] = int.Parse(Console.ReadLine());
    }
}
Console.WriteLine("Input elements in the second matrix:");
for(int i = 0; i < size ; i++)
{
    for(int j = 0; j < size; j++)
    {
        Console.Write($"element - [{i}],[{j}] : ");
        secondmatrix[i, j] = int.Parse(Console.ReadLine());
    }
}
for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        sumMatrix[i, j] = firstmatrix[i, j] + secondmatrix[i, j];
    }
}
Console.WriteLine("The First matrix is:");
for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write($"{firstmatrix[i, j]} ");
    }
    Console.WriteLine();
}

Console.WriteLine("The Second matrix is:");
for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write($"{secondmatrix[i, j]} ");
    }
    Console.WriteLine();
}

Console.WriteLine("The Addition of two matrix is:");
for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write($"{sumMatrix[i, j]} ");
    }
    Console.WriteLine();
}
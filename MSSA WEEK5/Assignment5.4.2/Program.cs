/*Write a C# Sharp program to find the sum of the right diagonals of a matrix.
Test Data :
Input the size of the square matrix : 2
Input elements in the first matrix :
element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4
Expected Output :
The matrix is :
1 2
3 4
Addition of the right Diagonal elements is :5*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Input the size of the square matrix: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[,] matrix = new int[n, n];
        int sum = 0;

        Console.WriteLine("Input elements in the first matrix:");

        // Input matrix elements
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"element - [{i}],[{j}] : ");
                matrix[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("The matrix is:");

     for (int i = 0; i < n; i++)
        {
            //nested loop to print the matrix and calculate the sum of right diagonal elements
            for (int j = 0; j < n; j++)
            {
                Console.Write(matrix[i, j] + " ");

                if (i + j == n - 1)
                {
                    sum += matrix[i, j];
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Addition of the right Diagonal elements is : {sum}");
    }
}

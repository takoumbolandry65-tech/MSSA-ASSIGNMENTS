using System;

class Program
{
    static void Rotate(int[,] matrix)
    {
        int n = matrix.GetLength(0);

        // we Transpose the matrix
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int temp = matrix[i, j];
                matrix[i, j] = matrix[j, i];
                matrix[j, i] = temp;
            }
        }

        // Reverse each row
        for (int i = 0; i < n; i++)
        {
            int left = 0;
            int right = n - 1;

            while (left < right)
            {
                int temp = matrix[i, left];
                matrix[i, left] = matrix[i, right];
                matrix[i, right] = temp;

                left++;
                right--;
            }
        }
    }

 static void PrintMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matrix[i, j] + "");
            }

            Console.WriteLine();
        }
    }

static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine("Original Matrix:");
        PrintMatrix(matrix);

        Rotate(matrix);

        Console.WriteLine("Rotated Matrix:");
        PrintMatrix(matrix);
    }
}

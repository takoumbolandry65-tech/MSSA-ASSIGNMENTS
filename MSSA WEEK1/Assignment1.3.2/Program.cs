/*Write a console application in C# to explore 
different ways in which array is declared and initialized and 
explore different properties and methods of Array class.*/
class Program
{
    static void Main()
    {
        // Declare and initialize an array
        int[] numbers = { 10, 20, 30, 40, 50 };

        Console.WriteLine("Method 1: Array Initialization");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        // Declare an array with a fixed size
        int[] scores = new int[3];

        scores[0] = 80;
        scores[1] = 90;
        scores[2] = 100;

        Console.WriteLine("Method 2: Fixed Size Array");
        foreach (int score in scores)
        {
            Console.WriteLine(score);
        }

        // Initialize using the new keyword
        string[] names = new string[]
        {
            "John", "Mary", "David"
        };

        Console.WriteLine("Method 3: String Array");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        // Array Length property
        Console.WriteLine("Array Length:");
        Console.WriteLine(numbers.Length);

        // Array Rank property
        Console.WriteLine("Array Rank:");
        Console.WriteLine(numbers.Rank);

        // Array Sort method
        int[] values = { 50, 10, 40, 20, 30 };

        Array.Sort(values);

        Console.WriteLine("\nSorted Array:");
        foreach (int value in values)
        {
            Console.WriteLine(value);
        }

        // Array Reverse method
        Array.Reverse(values);

        Console.WriteLine("Reversed Array:");
        foreach (int value in values)
        {
            Console.WriteLine(value);
        }

        // Array IndexOf method
        int index = Array.IndexOf(values, 30);

        Console.WriteLine("Index of 30:");
        Console.WriteLine(index);

        // Array Clear method
        Array.Clear(values, 0, values.Length);

        Console.WriteLine("Array After Clear:");
        foreach (int value in values)
        {
            Console.WriteLine(value);
        }

        
    }
}
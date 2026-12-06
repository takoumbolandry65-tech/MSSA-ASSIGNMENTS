/*
Write a program in C# Sharp to count the frequency of each element of an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43
Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times*/

Console.Write("Input the number of elements to be stored in the array :");

int[] arr = new int[Convert.ToInt32(Console.ReadLine())];
int[] freq = new int[arr.Length];


for (int i = 0; i < arr.Length; i++)
{
    Console.Write("element - {0} : ", i);
    arr[i] = Convert.ToInt32(Console.ReadLine());
    freq[i] = -1;
}
for (int i = 0; i < arr.Length; i++)
{
    int count = 1;
    for (int j = i + 1; j < arr.Length; j++)
    {
        if (arr[i] == arr[j])
        {
            count++;
            freq[j] = 0;
        }
    }
    if (freq[i] != 0)
    {
        freq[i] = count;
    }
}
Console.WriteLine("Frequency of all elements of array :");
for (int i = 0; i < arr.Length; i++)
{
    if (freq[i] != 0)
    {
        Console.WriteLine("{0} occurs {1} times", arr[i], freq[i]);
    }
}
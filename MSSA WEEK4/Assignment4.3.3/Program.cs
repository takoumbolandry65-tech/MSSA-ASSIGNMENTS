/*
 Write a program in C# Sharp to print all unique elements in an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 1
element - 1 : 5
element - 2 : 1
Expected Output :
The unique elements found in the array are :
5*/
 Console.Write("Input the number of elements to be stored in the array :");
 int[] arr = new int[Convert.ToInt32(Console.ReadLine())];

for (int i = 0; i < arr.Length; i++)

{
    Console.Write("element - {0} : ", i);
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("The unique elements found in the array are :");
for (int i = 0; i < arr.Length; i++)

{
    int j;
    for (j = 0; j < arr.Length; j++)
    {
        if (i != j && arr[i] == arr[j])
        {
            break;
        }
    }
    if (j == arr.Length)
    {
        Console.WriteLine(arr[i]);
    }
}

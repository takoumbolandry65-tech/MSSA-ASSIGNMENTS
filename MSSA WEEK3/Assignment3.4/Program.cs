
int[] numbers = { 0, 2, 1, 1, 9, 1, 1 };

Console.WriteLine("Original Array:");
Console.WriteLine(string.Join(",", numbers));

ReplaceConsecutiveOnes(numbers);

Console.WriteLine("Updated Array:");
Console.WriteLine(string.Join(",", numbers));

static void ReplaceConsecutiveOnes(int[] arr)
{
    for (int i = 0; i < arr.Length - 1; i++)
    {
        if (arr[i] == 1 && arr[i + 1] == 1)
        {
            arr[i] = 0;
            arr[i + 1] = 0;

            break;
        }
    }
}
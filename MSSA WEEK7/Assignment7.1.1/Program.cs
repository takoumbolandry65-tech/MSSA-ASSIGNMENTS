/*You are a student who has recently taken an exam with your classmates.
However, the professor has not yet provided the students with a sorted list of exam scores. 
To make things easier, you write a program to sort exam scores in ascending order 
using the selection sort algorithm. This way, you can obtain the sorted list of scores and 
see how you performed compared to your classmates.
 Also, you choose selection sort since that is an easy way of implementation.*/
 using System;
 class program
 {
     static void SelectionSort(int[] arr)
     {
         int n = arr.Length;

         for (int i = 0; i < n - 1; i++)
         {
             int minIndex = i;

             for (int j = i + 1; j < n; j++)
             {
                 if (arr[j] < arr[minIndex])
                 {
                     minIndex = j;
                 }
             }

             int temp = arr[minIndex];
             arr[minIndex] = arr[i];
             arr[i] = temp;
         }
     }

     static void Main(string[] args)
     {
         Console.Write("Enter the number of exam scores: ");
         int size = Convert.ToInt32(Console.ReadLine());

         int[] scores = new int[size];

         Console.WriteLine("Enter the exam scores:");
for (int i = 0; i < size; i++)
         {
             scores[i] = Convert.ToInt32(Console.ReadLine());
         }

         SelectionSort(scores);

         Console.WriteLine("Sorted exam scores in ascending order:");
    foreach (int score in scores)
         {
             Console.Write(score + " ");
         }
     }
 }
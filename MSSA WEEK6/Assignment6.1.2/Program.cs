using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        LinkedList<int> numbers = new LinkedList<int>();

        // Adding elements
        numbers.AddLast(10);
        numbers.AddLast(20);
        numbers.AddLast(30);
        numbers.AddFirst(5);

        LinkedListNode<int>? node = numbers.Find(20);

        if (node != null)
        {
            numbers.AddAfter(node, 25);
            numbers.AddBefore(node, 15);
        }

      
        Console.WriteLine("LinkedList elements:");

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine($"First: {numbers.First?.Value}");
        Console.WriteLine($"Last: {numbers.Last?.Value}");
        Console.WriteLine($"Count: {numbers.Count}");

      
        numbers.RemoveFirst();
        numbers.RemoveLast();
        numbers.Remove(20);

        Console.WriteLine("\nAfter removing elements:");

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}

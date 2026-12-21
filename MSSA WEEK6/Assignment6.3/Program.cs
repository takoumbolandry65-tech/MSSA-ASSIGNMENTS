/* You are developing a program to manage a call queue of customers using the Queue  in C#. 
The program creates a queue of callers and demonstrates 
// the functionality of enqueueing elements into the queue and iterating over the elements and dequeuing.

Use linked lists*/
using System;
using System.Collections.Generic;

class Program
{
static void Main(string[] args)
    {
        LinkedList<string> callQueue = new LinkedList<string>();

        // Enqueue customers
        callQueue.AddLast("John");
        callQueue.AddLast("Mary");
        callQueue.AddLast("David");
        callQueue.AddLast("James");

        // Iterate over the queue
        Console.WriteLine("Customers waiting in the queue:");

    foreach (string customer in callQueue)
        {
            Console.WriteLine(customer);
        }

        Console.WriteLine($"Total customers: {callQueue.Count}");

        // Dequeue customers
        Console.WriteLine("Serving customers:");

    while (callQueue.Count > 0)
        {
            string customer = callQueue.First!.Value;

            Console.WriteLine($"Now serving: {customer}");

            callQueue.RemoveFirst();

            Console.WriteLine($"Customers remaining: {callQueue.Count}");
        }

        Console.WriteLine("All customers have been served.");
    }
}
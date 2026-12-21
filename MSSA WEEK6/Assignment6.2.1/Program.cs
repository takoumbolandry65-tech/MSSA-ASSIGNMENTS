using System;

class ArrayStack
{
    private int[] stack = new int[5];
    private int top = -1;

    // Push operation
    public void Push(int value)
    {
        if (top == stack.Length - 1)
        {
            Console.WriteLine("Stack Overflow");
        }
        else
        {
            top++;
            stack[top] = value;

            Console.WriteLine($"{value} pushed into the stack");
        }
    }


    public void Pop()
    {
        if (top == -1)
        {
            Console.WriteLine("Stack Underflow");
        }
        else
        {
            Console.WriteLine($"{stack[top]} popped from the stack");
            top--;
        }
    }
public void Peek()
    {
        if (top == -1)
        {
            Console.WriteLine("Stack is empty");
        }
        else
        {
            Console.WriteLine($"Top element: {stack[top]}");
        }
    }
public void Display()
    {
        if (top == -1)
        {
            Console.WriteLine("Stack is empty");
        }
        else
        {
            Console.WriteLine("Stack elements:");

            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(stack[i]);
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ArrayStack stack = new ArrayStack();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        stack.Display();

        stack.Pop();

        stack.Peek();

        stack.Display();
    }
}

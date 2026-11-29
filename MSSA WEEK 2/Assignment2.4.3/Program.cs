using System;

Console.Write("Input the value for X coordinate: ");
int x = int.Parse(Console.ReadLine()!);

Console.Write("Input the value for Y coordinate: ");
int y = int.Parse(Console.ReadLine()!);

if (x > 0 && y > 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the First quadrant.");
}
else if (x < 0 && y > 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the Second quadrant.");
}
else if (x < 0 && y < 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the Third quadrant.");
}
else if (x > 0 && y < 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the Fourth quadrant.");
}
else if (x == 0 && y == 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies at the origin.");
}
else if (x == 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies on the Y axis.");
}
else if (y == 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies on the X axis.");
}

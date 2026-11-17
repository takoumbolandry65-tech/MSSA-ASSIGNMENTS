using System;


public abstract class Shape
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Color { get; set; } = "";

    // Abstract method
    public abstract double CalculateArea();
}

// Circle inherits from Shape
public class Circle : Shape
{
    public double Radius { get; set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

// Square inherits from Shape
public class Square : Shape
{
    public double Side { get; set; }

    public override double CalculateArea()
    {
        return Side * Side;
    }
}

// Main 
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("1. Circle");
        Console.WriteLine("2. Square");

        Console.Write("Enter your choice: ");
        int choice = int.Parse(Console.ReadLine());

        Shape shape;

        switch (choice)
        {
            case 1:
                Circle circle = new Circle();

                Console.Write("Enter radius: ");
                circle.Radius = double.Parse(Console.ReadLine() ??);

                shape = circle;
                break;

            case 2:
                Square square = new Square();

                Console.Write("Enter side: ");
                square.Side = double.Parse(Console.ReadLine());

                shape = square;
                break;

            default:
                Console.WriteLine("Invalid choice.");
                return;
        }

        Console.WriteLine("Area: " + shape.CalculateArea());
    }
}

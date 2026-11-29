 /*Create a console application to overload “+” and “-“ operator 
 for adding the areas of 2 circles and getting their area difference respectively.*/

 using System; 

 class Circle
{
    public double Radius;

    //constructor to initialize Radius
    public Circle(double radius)
    {
        Radius = radius;
    }
//method CalculateArea
    public double CalculateArea()
{
     return Math.PI * Radius * Radius;
}


 // OVERLOAD the + operator

 public static double operator +(Circle c1, Circle c2)
{
    
   double Area1 = c1.CalculateArea();
   double Area2 = c2.CalculateArea();

   return Area1 + Area2;
}
// OVERLOAD the - operator
public static double operator -(Circle c1, Circle c2)
{
   double Area1 = c1.CalculateArea();
   double Area2 = c2.CalculateArea();

   return Area1 - Area2;
}
}

class Program
{
    static void Main()
    {
        // DISPLAY "Enter radius of first circle"
        Console.WriteLine("Enter radius of first circle:");
        double radius1 = double.Parse(Console.ReadLine()!);

        // DISPLAY "Enter radius of second circle"
        Console.WriteLine("Enter radius of second circle:");
        double radius2 = double.Parse(Console.ReadLine()!);

/* Create a structure named “Point” and 2 data members: 
X and Y coordinate. Declare 2 points: P1 and P2.
 Determine if P2 is to the right or left of P1 or on same axis , 
 by comparing the x xoordinates. 
 ( if p1.x is more than p2.x , it is to the right )*/
struct points
{
    public int x;
    public int y;
}
 public string  FirstName
    {
        get; set;
    }
 public string LastName
    {
        get; set;
    }
class Program
{
    static void Main()
    {
        Point P1 = new Point();
        Point P2 = new Point();
        
        Console.Write("Enter P1 X COORDDINATE: ");
        P1.X = int.Parse(Console.ReadLine());


        Console.Write("Enter P1 Y coordinate: ");
        P1.Y = int.Parse(Console.ReadLine()); 
        
        Console.Write("Enter P2 X coordinate: ");
        P2.X = int.Parse(Console.ReadLine());

        Console.Write("Enter P2 Y coordinate: ");
        P2.Y = int.Parse(Console.ReadLine());

      int difference = P2.X - P1.X;  
if (difference > 0)
{
    Console.WriteLine("P2 is to the right of P1");
}
else if (difference < 0)
{
    Console.WriteLine("P2 is to the left of P1");
}
else
{
    Console.WriteLine("Both points are on the same  axis");
}
            
            
            }
}
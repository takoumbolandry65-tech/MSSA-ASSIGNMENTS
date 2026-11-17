/*Write a program in C# to calculate area of 
triangle, square and rectangle. Write 3 different functions 
for each shape to take dimensions of figure and display the area. 
You may create menus.*/

using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks.Dataflow;

Console.WriteLine("1. Triangle");
Console.WriteLine("2. Square");
Console.WriteLine("3. rectangle");


Console.WriteLine("Please enter choice");
int choice = int.Parse(Console.ReadLine());


switch (choice)
{
 case 1 : 
    TriangleArea();
     break;
 case 2 :
      SquareArea();
      break;
 case 3 :
     RectangleArea();
     break;  

static void TriangleArea(){
/*fuction to calculate the area of a triangle*/

   Console.WriteLine("Please enter the base");
   double Base = double.Parse(Console.ReadLine());
   Console.WriteLine("Please enter the height");
   double height = double.Parse(Console.ReadLine());

   double area = Base * height / 2;
   Console.WriteLine("Triangle area: " + area);
     
}


/* fuction to calculate the size of square*/

static void SquareArea()
        {
           Console.WriteLine("Please enter the first side");
             double side = double.Parse(Console.ReadLine()); 
               double area = side * side;
            Console.WriteLine("Square area: " + area);
        }

 
static void RectangleArea()
{
    Console.WriteLine("Please enter the length");
    double length = double.Parse(Console.ReadLine());
    Console.WriteLine("Please enter the width");
    double width = double.Parse (Console.ReadLine());
     double area = length * width;
  

  Console.WriteLine("Rectangle area:" + area);
  

//fuction to calculate the size of a rectangle

}  

}

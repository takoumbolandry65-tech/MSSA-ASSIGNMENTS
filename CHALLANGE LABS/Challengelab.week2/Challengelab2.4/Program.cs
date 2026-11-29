using System;

Console.Write("Input the Roll Number of the student: ");
string rollNumber = Console.ReadLine() ?? "";

Console.Write("Input the Name of the Student: ");
string name = Console.ReadLine() ?? "";

Console.Write("Input the marks of Physics, Chemistry and Computer Application: ");
string[] marks = (Console.ReadLine() ?? "")
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

if (marks.Length != 3 ||
    !int.TryParse(marks[0], out int physics) ||
    !int.TryParse(marks[1], out int chemistry) ||
    !int.TryParse(marks[2], out int computerApplication))
{
    Console.WriteLine("Enter three whole-number marks separated by spaces.");
    return;
}

if (physics < 0 || physics > 100 ||
    chemistry < 0 || chemistry > 100 ||
    computerApplication < 0 || computerApplication > 100)
{
    Console.WriteLine("Each mark must be between 0 and 100.");
    return;
}

int total = physics + chemistry + computerApplication;
double percentage = total / 300.0 * 100;

string division;

if (percentage >= 60)
{
    division = "First";
}
else if (percentage >= 45)
{
    division = "Second";
}
else if (percentage >= 35)
{
    division = "Third";
}
else
{
    division = "Fail";
}

Console.WriteLine($"Roll No : {rollNumber}");
Console.WriteLine($"Name of Student : {name}");
Console.WriteLine($"Marks in Physics : {physics}");
Console.WriteLine($"Marks in Chemistry : {chemistry}");
Console.WriteLine($"Marks in Computer Application : {computerApplication}");
Console.WriteLine($"Total Marks = {total}");
Console.WriteLine($"Percentage = {percentage:F2}");
Console.WriteLine($"Division = {division}");
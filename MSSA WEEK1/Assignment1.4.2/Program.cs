/*Write a class: “Student” with private data members:
 StudentId ( int), StudentFname (string), StudentLname (string ), 
 StudentGrade ( char ) and 
 public properties for each data member. 
 Instantiate the class and assign data to properties. 
 Display the data back on console.*/
Student student = new Student();

student.StudentId = 10;
student.StudentFname = "sinedje";
student.StudentLname = "landry";
student.StudentGrade = 'A';


Console.WriteLine("Student ID: " + student.StudentId);
Console.WriteLine("First Name: " + student.StudentFname);
Console.WriteLine("Last Name: " + student.StudentLname);
Console.WriteLine("Grade: " + student.StudentGrade);

 class Student
{
    private int studentId;
    private string studentFname = "";
    private string studentLname = "";
    private char studentGrade;

public int StudentId
    {
        get { return studentId; }
        set { studentId = value; }
    }
public string StudentFname 
{
   get{return studentFname;}
   set{ studentFname = value;} 
}
public string StudentLname
    {
        get{return studentLname;}
        set{ studentLname = value;}
    }
public char StudentGrade
    {
        get{ return studentGrade;}
        set{studentGrade = value;}
    }
}
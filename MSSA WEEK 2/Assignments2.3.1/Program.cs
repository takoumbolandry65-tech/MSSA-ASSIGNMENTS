//Write a console application to create a text file and save your basic details 
//like name, age, address ( use dummy data). 
//Read the details from same file and print on console.
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
      
        string filePath = "details.txt";

    
        string name = "sinedje landry";
        int age = 25;
        string address = "26628 fort Street, New York";

        // details to the text file
        File.WriteAllText(filePath,
            "Name: " + name + "\n" +
            "Age: " + age + "\n" +
            "Address: " + address);

        Console.WriteLine("File was created successfully!");

        // Read details from the file
        string details = File.ReadAllText(filePath);

       
        Console.WriteLine("Details from the file:");
        Console.WriteLine(details);
    }
}
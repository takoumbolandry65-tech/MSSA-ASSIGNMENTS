using System;

class House
{
    public int HouseNumber { get; set; }
    public string Address { get; set; }
    public string HouseType { get; set; }

   
    public House? Next { get; set; }

    // Constructor to initialize house details
    public House(int number, string address, string type)
    {
        HouseNumber = number;
        Address = address;
        HouseType = type;
        Next = null;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"House Number: {HouseNumber}");
        Console.WriteLine($"Address: {Address}");
        Console.WriteLine($"House Type: {HouseType}");
    }
}

class HouseLinkedList
{
    private House? head = null;

    public void AddHouse(int number, string address, string type)
    {
        House newHouse = new House(number, address, type);

        if (head == null)
        {
            head = newHouse;
        }
        else
        {
            House current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newHouse;
        }

        Console.WriteLine("House added successfully.");
    }

      public void SearchHouse(int number)
    {
        House? current = head;

        while (current != null)
        {
            if (current.HouseNumber == number)
            {
                Console.WriteLine("\nHouse found!");
                current.DisplayDetails();
                return;
            }

            current = current.Next;
        }

        Console.WriteLine("House not found.");
    }

    // Display all houses in the linked list
    public void DisplayAll()
    {
        if (head == null)
        {
            Console.WriteLine("No houses available.");
            return;
        }

        House? current = head;

        Console.WriteLine("\nList of Houses:");

        while (current != null)
        {
            current.DisplayDetails();
            current = current.Next;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        HouseLinkedList houses = new HouseLinkedList();

  
        houses.AddHouse(101, "Main Street", "Ranch");
        houses.AddHouse(102, "Park Avenue", "Colonial");
        houses.AddHouse(103, "Oak Street", "Townhouse");

        int choice = 0;

        do
        {
            Console.WriteLine("\n===== HOUSE MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add House");
            Console.WriteLine("2. Search House");
            Console.WriteLine("3. Display All Houses");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter house number: ");

                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("Invalid house number.");
                        break;
                    }

                    Console.Write("Enter address: ");
                    string address = Console.ReadLine() ?? "";

                    Console.Write("Enter house type: ");
                    string type = Console.ReadLine() ?? "";

                    houses.AddHouse(number, address, type);
                    break;

                case 2:
                    Console.Write("Enter house number to search: ");

                    if (int.TryParse(Console.ReadLine(), out int searchNumber))
                    {
                        houses.SearchHouse(searchNumber);
                    }
                    else
                    {
                        Console.WriteLine("Invalid house number.");
                    }

                    break;

                case 3:
                    houses.DisplayAll();
                    break;

                case 4:
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 4);
    }
}

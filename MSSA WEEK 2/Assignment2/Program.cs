
using System;


// Base Class (Parent)
public class Vehicle
{
    public string Brand { get; set; } = "";
    public int Year { get; set; }

    public void StartEngine()
    {
        Console.WriteLine("Vehicle engine started.");
    }

    public void StopEngine()
    {
        Console.WriteLine("Vehicle engine stopped.");
    }
}

//  Inherits from Vehicle
public class MilitaryVehicle : Vehicle
{
    public string UnitName { get; set; } = "";
    public string VehicleID { get; set; } = "";

    public void PerformMission()
    {
        Console.WriteLine("Military vehicle is performing a mission.");
    }
}

// Humvee Class will Inherits from MilitaryVehicle
public class Humvee : MilitaryVehicle
{
    public int PassengerCapacity { get; set; }

    public void TransportSoldiers()
    {
        Console.WriteLine("Humvee is transporting soldiers.");
    }
}

// Tank Class will Inherits from MilitaryVehicle
public class Tank : MilitaryVehicle
{
    public string ArmorType { get; set; } = "";

    public void ActivateDefense()
    {
        Console.WriteLine("Tank defense system activated.");
    }
}

// MilitaryTruck Class will Inherits from MilitaryVehicle
public class MilitaryTruck : MilitaryVehicle
{
    public double CargoCapacity { get; set; }

    public void TransportSupplies()
    {
        Console.WriteLine("Military truck is transporting supplies.");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Military Vehicle Class Hierarchy");

        Humvee humvee = new Humvee();
        humvee.Brand = "AM General";
        humvee.Year = 2020;
        humvee.PassengerCapacity = 4;

        Console.WriteLine("Brand: " + humvee.Brand);
        Console.WriteLine("Year: " + humvee.Year);
        Console.WriteLine("Passenger Capacity: " + humvee.PassengerCapacity);

        humvee.StartEngine();
        humvee.PerformMission();
        humvee.TransportSoldiers();
    }
}
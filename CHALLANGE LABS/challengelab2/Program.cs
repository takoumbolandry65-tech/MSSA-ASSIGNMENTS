Console.Write("Please enter temperature in Fahrenheit: ");
int temp = int.Parse(Console.ReadLine());

if (temp <= 10)
{
    Console.WriteLine("Freezing weather");
}
else if (temp <= 20)
{
    Console.WriteLine("Very Cold weather");
}
else if (temp <= 35)
{
    Console.WriteLine("Cold weather");
}
else if (temp <= 50)
{
    Console.WriteLine("Normal in Weather");
}
else if (temp <= 65)
{
    Console.WriteLine("Its Hot");
}
else if (temp <= 80)
{
    Console.WriteLine("Its very hot");
}
else
{
    Console.WriteLine("Extremely hot weather");
}
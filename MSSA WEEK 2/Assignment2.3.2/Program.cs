//Design a tip calculator : enter the bill total, tip % and
//display grand total after adding tip.

//Use the format specifiers to display currency, % symbol.


using System.Dynamic;
using System.Globalization;

Console.WriteLine("Enter the total bill: ");
double totalbill = double.Parse(Console.ReadLine()??"0");

Console.WriteLine("enter the tip percentage: ");
double tipPercentage = double.Parse(Console.ReadLine()??"0");

if (totalbill < 0 || tipPercentage < 0)
{
    Console.WriteLine("Invalid! please enter a value greater than 0");
}
else
{
    double tipAmount = totalbill * (tipPercentage / 100);
    double totalgrand = totalbill + tipAmount;

    Console.WriteLine($"total Bill: {totalbill.ToString("C2",CultureInfo.CreateSpecificCulture("fr-FR"))} ");
    Console.WriteLine($"tipPercentage:{tipPercentage/100:P0}");
    Console.WriteLine($"tip Amount:  {tipAmount.ToString("C2",CultureInfo.CreateSpecificCulture("fr-FR"))}");
    Console.WriteLine($"total: {totalgrand.ToString("C2",CultureInfo.CreateSpecificCulture("fr-FR"))}");
    
    }

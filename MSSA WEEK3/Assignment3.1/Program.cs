using System.Text;


Console.WriteLine("Return even numbers!");

Console.WriteLine(ReturnEvenNumbers());

static string ReturnEvenNumbers()
{
   StringBuilder result = new StringBuilder();

for (int i = 2; i <= 98; i += 2)
{
    if (result.Length > 0)
    {
    result.Append(", ");
    }
    result.Append(i);
}
        return result.ToString();
    }
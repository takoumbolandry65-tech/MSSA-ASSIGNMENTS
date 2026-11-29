const string correctUserId = "admin";
const string correctPassword = "mssa123";
const int maxAttempts = 3;

for (int attempt = 1; attempt <= maxAttempts; attempt++)
{
    Console.Write("Enter user ID: ");
    string userId = Console.ReadLine() ?? "";

    Console.Write("Enter password: ");
    string password = Console.ReadLine() ?? "";

    if (userId == correctUserId && password == correctPassword)
    {
        Console.WriteLine("Access granted.");
        return;
    }

    int attemptsLeft = maxAttempts - attempt;

    if (attemptsLeft > 0)
    {
        Console.WriteLine($"Incorrect user ID or password. Attempts left: {attemptsLeft}");
    }
}

Console.WriteLine("Access denied.");
const string correctPin = "1234";
int attemptsLeft = 3;
bool isAuthenticated = false;

while (attemptsLeft > 0)
{
    Console.Write("Enter PIN: ");
    string? input = Console.ReadLine()?.Trim();

    if (input == correctPin)
    {
        isAuthenticated = true;
        break;
    }

    attemptsLeft--;
    Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked.");
    return;
}

Console.WriteLine("Menu opened.");
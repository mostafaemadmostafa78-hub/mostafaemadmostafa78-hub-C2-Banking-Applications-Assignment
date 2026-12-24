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
const decimal openingBalance = 15000m;
decimal balance = openingBalance;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;
bool isRunning = true;
while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1":
            Console.WriteLine($"Current balance: {balance:N2} EGP");
            break;

        case "2":
            // Story 1.3: Cash Withdrawal (هنكملها في الخطوة الجاية)
            Console.WriteLine("Withdraw Cash - coming in Story 1.3.");
            break;

        case "3":
            // Story 1.4: Cash Deposit (هنكملها بعدها)
            Console.WriteLine("Deposit Cash - coming in Story 1.4.");
            break;

        case "4":
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            break;
    }

}
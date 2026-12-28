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

const decimal openingBalance = 15000m;
const decimal minWithdraw = 100m;
const decimal maxWithdrawPerTx = 5000m;
const decimal dailyWithdrawLimit = 10000m;

decimal balance = openingBalance;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;

int notes200 = 20;
int notes100 = 30;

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
            Console.Write("Enter amount to withdraw: ");
            string? amountInput = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0m)
            {
                Console.WriteLine("Withdrawal declined: invalid amount.");
                break;
            }

            if (amount < minWithdraw)
            {
                Console.WriteLine($"Withdrawal declined: minimum amount is {minWithdraw:N2} EGP.");
                break;
            }

            if (amount > maxWithdrawPerTx)
            {
                Console.WriteLine($"Withdrawal declined: maximum per transaction is {maxWithdrawPerTx:N2} EGP.");
                break;
            }

            if (amount % 100m != 0m)
            {
                Console.WriteLine("Withdrawal declined: amount must be a multiple of 100 EGP.");
                break;
            }

            if (amount > balance)
            {
                Console.WriteLine("Withdrawal declined: insufficient balance.");
                break;
            }

            if (totalWithdrawn + amount > dailyWithdrawLimit)
            {
                decimal remainingDailyLimit = dailyWithdrawLimit - totalWithdrawn;
                Console.WriteLine($"Withdrawal declined: exceeds daily limit. Remaining daily limit: {remainingDailyLimit:N2} EGP.");
                break;
            }

            int needed200 = (int)(amount / 200m);
            if (needed200 > notes200)
            {
                needed200 = notes200;
            }

            decimal remainingAfter200 = amount - (needed200 * 200m);
            int needed100 = (int)(remainingAfter200 / 100m);
            decimal remainingAfter100 = remainingAfter200 - (needed100 * 100m);

            if (remainingAfter100 != 0m || needed100 > notes100)
            {
                Console.WriteLine("Withdrawal declined: ATM cannot dispense the exact amount with available notes.");
                break;
            }

            notes200 -= needed200;
            notes100 -= needed100;
            balance -= amount;
            totalWithdrawn += amount;

            Console.WriteLine($"Withdrawal approved: {amount:N2} EGP");
            Console.WriteLine($"Dispensed: {needed200} x 200 EGP, {needed100} x 100 EGP");
            Console.WriteLine($"New balance: {balance:N2} EGP");
            break;

        case "3":
            // Story 1.4: Cash Deposit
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
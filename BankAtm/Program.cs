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
const decimal maxDepositPerTx = 20000m;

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
            Console.Write("Enter number of notes to deposit: ");
            string? countInput = Console.ReadLine()?.Trim();

            if (!int.TryParse(countInput, out int noteCount) || noteCount <= 0)
            {
                Console.WriteLine("No deposit made: invalid note count.");
                break;
            }

            decimal acceptedAmount = 0m;
            int accepted200 = 0;
            int accepted100 = 0;

            for (int i = 1; i <= noteCount; i++)
            {
                Console.Write($"Enter note {i} value: ");
                string? noteInput = Console.ReadLine()?.Trim();

                if (!int.TryParse(noteInput, out int noteValue) || (noteValue != 100 && noteValue != 200))
                {
                    Console.WriteLine($"Note {i} rejected: only 100 and 200 EGP notes are accepted.");
                    continue;
                }

                if (acceptedAmount + noteValue > maxDepositPerTx)
                {
                    Console.WriteLine($"Note {i} rejected: single deposit limit ({maxDepositPerTx:N2} EGP) reached. Stopping.");
                    break;
                }

                acceptedAmount += noteValue;
                if (noteValue == 200)
                {
                    accepted200++;
                }
                else
                {
                    accepted100++;
                }
            }

            if (acceptedAmount == 0m)
            {
                Console.WriteLine("No deposit made.");
                break;
            }

            notes200 += accepted200;
            notes100 += accepted100;
            balance += acceptedAmount;
            totalDeposited += acceptedAmount;

            Console.WriteLine($"Deposit accepted: {acceptedAmount:N2} EGP ({accepted200} x 200 EGP, {accepted100} x 100 EGP)");
            Console.WriteLine($"New balance: {balance:N2} EGP");
            break;

        case "4":
            Console.WriteLine();
            Console.WriteLine("=== Session Summary ===");
            Console.WriteLine($"Opening balance: {openingBalance:N2} EGP");
            Console.WriteLine($"Total withdrawn: {totalWithdrawn:N2} EGP");
            Console.WriteLine($"Total deposited: {totalDeposited:N2} EGP");
            Console.WriteLine($"Closing balance: {balance:N2} EGP");

            if (balance > openingBalance)
            {
                Console.WriteLine("Balance status: increased");
            }
            else if (balance < openingBalance)
            {
                Console.WriteLine("Balance status: decreased");
            }
            else
            {
                Console.WriteLine("Balance status: unchanged");
            }

            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
            break;
    }
}
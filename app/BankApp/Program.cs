using BankApp;

Console.WriteLine("=== Welcome to BankApp ===\n");

BankAccount? account = null;

while (true)
{
    Console.WriteLine("1. Create Account");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Withdraw");
    Console.WriteLine("4. Check Balance");
    Console.WriteLine("5. Exit");
    Console.Write("\nChoose an option: ");

    var choice = Console.ReadLine()?.Trim();

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Enter account holder name: ");
                var name = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Enter initial balance: ");
                if (decimal.TryParse(Console.ReadLine(), out var initial))
                {
                    account = new BankAccount(name, initial);
                    Console.WriteLine($"\nAccount created for {account.AccountHolder} with balance {account.Balance:C}\n");
                }
                else
                {
                    Console.WriteLine("\nInvalid amount.\n");
                }
                break;

            case "2":
                EnsureAccount();
                Console.Write("Enter deposit amount: ");
                if (decimal.TryParse(Console.ReadLine(), out var deposit))
                {
                    account!.Deposit(deposit);
                    Console.WriteLine($"\nDeposited {deposit:C}. New balance: {account.Balance:C}\n");
                }
                else
                {
                    Console.WriteLine("\nInvalid amount.\n");
                }
                break;

            case "3":
                EnsureAccount();
                Console.Write("Enter withdrawal amount: ");
                if (decimal.TryParse(Console.ReadLine(), out var withdrawal))
                {
                    account!.Withdraw(withdrawal);
                    Console.WriteLine($"\nWithdrew {withdrawal:C}. New balance: {account.Balance:C}\n");
                }
                else
                {
                    Console.WriteLine("\nInvalid amount.\n");
                }
                break;

            case "4":
                EnsureAccount();
                Console.WriteLine($"\nAccount: {account!.AccountHolder}");
                Console.WriteLine($"Balance: {account.Balance:C}\n");
                break;

            case "5":
                Console.WriteLine("Goodbye!");
                return;

            default:
                Console.WriteLine("\nInvalid option.\n");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError: {ex.Message}\n");
    }
}

void EnsureAccount()
{
    if (account is null)
        throw new InvalidOperationException("Please create an account first (option 1).");
}

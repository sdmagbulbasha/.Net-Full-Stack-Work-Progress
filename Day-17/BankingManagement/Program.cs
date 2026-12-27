
namespace BankingManagement;

public class Program
{
    private static readonly List<BankAccount> accounts = new();

    public static void Main(string[] args)
    {
        BankAccount.DisplayBankName();

        bool exit = false;

        do
        {
            DisplayMenu();

            Console.Write("Enter your choice: ");
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    CreateNewAccount();
                    break;

                case 2:
                    BankAccount? depositAccount = SelectAccount();

                    if (depositAccount != null)
                    {
                        Console.Write("Enter deposit amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        {
                            depositAccount.Deposit(depositAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                    }
                    break;

                case 3:
                    BankAccount? withdrawAccount = SelectAccount();

                    if (withdrawAccount != null)
                    {
                        Console.Write("Enter withdrawal amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            withdrawAccount.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                    }
                    break;

                case 4:
                    BankAccount? balanceAccount = SelectAccount();
                    balanceAccount?.CheckBalance();
                    break;

                case 5:
                    BankAccount? detailsAccount = SelectAccount();
                    detailsAccount?.DisplayAccountDetails();
                    break;

                case 6:
                    BankAccount? historyAccount = SelectAccount();
                    historyAccount?.DisplayTransactions();
                    break;

                case 7:
                    BankAccount? interestAccount = SelectAccount();
                    interestAccount?.CalculateInterest();
                    break;

                case 8:
                    TransferMoney();
                    break;

                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                case 10:
                    DemonstrateLoanCalculation();
                    break;

                case 11:
                    ProcessMultipleDeposits();
                    break;

                case 12:
                    Console.Write("Enter a character: ");
                    int character = Console.Read();

                    if (character != -1)
                    {
                        Console.WriteLine($"You entered: {(char)character}");
                    }

                    Console.ReadLine();
                    Console.Clear();
                    BankAccount.DisplayBankName();
                    break;

                case 13:
                    exit = true;
                    Console.WriteLine("Thank you for using ABC Bank!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Select an option from 1 to 13.");
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.WriteLine();
            }

        } while (!exit);

        Console.WriteLine("Application closed.");
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n========== BANKING MANAGEMENT SYSTEM ==========");
        Console.WriteLine("1.  Create Account");
        Console.WriteLine("2.  Deposit");
        Console.WriteLine("3.  Withdraw");
        Console.WriteLine("4.  Check Balance");
        Console.WriteLine("5.  Display Account Details");
        Console.WriteLine("6.  Transaction History");
        Console.WriteLine("7.  Calculate Interest");
        Console.WriteLine("8.  Transfer Money");
        Console.WriteLine("9.  Bank Statistics");
        Console.WriteLine("10. Calculate Loan Details");
        Console.WriteLine("11. Process Multiple Deposits");
        Console.WriteLine("12. Read Character and Clear Screen");
        Console.WriteLine("13. Exit");
        Console.WriteLine("================================================");
    }

    private static void CreateNewAccount()
    {
        BankAccount account = new();

        account.CreateAccount();

        if (account.isActive)
        {
            foreach (BankAccount existingAccount in accounts)
            {
                if (existingAccount.accountNumber == account.accountNumber)
                {
                    Console.WriteLine("This account number already exists.");
                    account.isActive = false;
                    BankAccount.totalAccounts--;
                    return;
                }
            }

            accounts.Add(account);
            Console.WriteLine("Account added to the banking system.");
        }
    }

    private static BankAccount? SelectAccount()
    {
        if (accounts.Count == 0)
        {
            Console.WriteLine("No accounts found. Create an account first.");
            return null;
        }

        Console.Write("Enter account number: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Invalid account number.");
            return null;
        }

        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
            {
                return account;
            }
        }

        Console.WriteLine("Account not found.");
        return null;
    }

    private static void TransferMoney()
    {
        Console.WriteLine("\n========== MONEY TRANSFER ==========");

        BankAccount? sender = SelectAccount();

        if (sender == null)
        {
            return;
        }

        Console.Write("Enter receiver account number: ");

        if (!long.TryParse(Console.ReadLine(), out long receiverNumber))
        {
            Console.WriteLine("Invalid receiver account number.");
            return;
        }

        BankAccount? receiver = null;

        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == receiverNumber)
            {
                receiver = account;
                break;
            }
        }

        if (receiver == null)
        {
            Console.WriteLine("Receiver account not found.");
            return;
        }

        Console.Write("Enter transfer amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        sender.TransferAmount(receiver, amount);
    }

    private static void DemonstrateLoanCalculation()
    {
        Console.WriteLine("\n========== LOAN CALCULATION ==========");

        Console.Write("Enter loan principal: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal principal) ||
            principal <= 0)
        {
            Console.WriteLine("Enter a valid positive principal.");
            return;
        }

        Console.Write("Enter annual interest rate: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal rate) ||
            rate < 0)
        {
            Console.WriteLine("Enter a valid interest rate.");
            return;
        }

        Console.Write("Enter loan duration in years: ");

        if (!int.TryParse(Console.ReadLine(), out int years) ||
            years <= 0)
        {
            Console.WriteLine("Enter a valid duration.");
            return;
        }

        BankAccount.CalculateLoanDetails(
            principal,
            rate,
            years,
            out decimal interest,
            out decimal totalAmount
        );

        Console.WriteLine($"Loan Interest: Rs. {interest:F2}");
        Console.WriteLine($"Total Loan Amount: Rs. {totalAmount:F2}");

        decimal annualInterest =
            BankAccount.CalculateAnnualInterest(principal, rate);

        Console.WriteLine($"One-year Simple Interest: Rs. {annualInterest:F2}");
    }

    private static void ProcessMultipleDeposits()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        Console.Write("How many deposits do you want to process? ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Enter a valid number of deposits.");
            return;
        }

        for (int i = 1; i <= count; i++)
        {
            Console.Write($"Enter deposit amount {i}: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                amount <= 0)
            {
                Console.WriteLine("Invalid deposit. Skipping this amount.");
                continue;
            }

            account.Deposit(amount);
        }

        Console.WriteLine("Multiple deposit processing completed.");
    }
}

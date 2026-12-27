
namespace BankingManagement;

public class BankAccount
{
    public long accountNumber;
    public string accountHolderName = string.Empty;
    public decimal balance;
    public string accountType = string.Empty;
    public int age;
    public char gender;
    public bool isActive;

    public static string bankName = "ABC Bank";
    public static int totalAccounts;
    public static int totalTransactions;

    public const decimal MINIMUM_BALANCE = 500m;
    public const decimal MAXIMUM_WITHDRAWAL = 25000m;

    public readonly DateTime accountCreatedDate = DateTime.Now;

    private string accountPin = string.Empty;
    private int nextTransactionId = 1;
    private readonly List<Transaction> transactions = new();

    public void CreateAccount()
    {
        Console.WriteLine("\n========== CREATE BANK ACCOUNT ==========");

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(accountHolderName))
        {
            Console.Write("Name cannot be empty. Enter name: ");
            accountHolderName = Console.ReadLine() ?? "";
        }

        Console.Write("Enter 10-digit Account Number: ");

        while (!long.TryParse(Console.ReadLine(), out accountNumber) ||
               !ValidateAccountNumber(accountNumber))
        {
            Console.Write("Invalid account number. Enter a 10-digit number: ");
        }

        Console.Write("Enter Age: ");

        while (!int.TryParse(Console.ReadLine(), out age) || age < 18 || age > 100)
        {
            Console.Write("Enter a valid age between 18 and 100: ");
        }

        Console.Write("Enter Gender (M/F/O): ");
        string genderInput = Console.ReadLine() ?? "";

        while (genderInput.Length != 1 ||
               !"MFOmfo".Contains(genderInput))
        {
            Console.Write("Enter M, F, or O: ");
            genderInput = Console.ReadLine() ?? "";
        }

        gender = char.ToUpper(genderInput[0]);

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Savings");
        Console.WriteLine("2. Current");
        Console.WriteLine("3. Salary");

        int choice = ReadInteger("Enter choice: ", 1, 3);

        switch (choice)
        {
            case 1:
                accountType = "Savings";
                break;
            case 2:
                accountType = "Current";
                break;
            case 3:
                accountType = "Salary";
                break;
        }

        Console.Write("Create a 4-digit PIN: ");
        accountPin = Console.ReadLine() ?? "";

        while (accountPin.Length != 4 ||
               !int.TryParse(accountPin, out _))
        {
            Console.Write("Enter exactly 4 digits: ");
            accountPin = Console.ReadLine() ?? "";
        }

        Console.Write("Enter Opening Balance (minimum Rs. 500): ");

        while (!decimal.TryParse(Console.ReadLine(), out balance) ||
               balance < MINIMUM_BALANCE)
        {
            Console.Write("Enter a valid opening balance: ");
        }

        isActive = true;
        totalAccounts++;

        Console.WriteLine("\nAccount created successfully!");
        DisplayAccountDetails();
    }

    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
        }
        else
        {
            UpdateBalance(ref balance, amount);
            AddTransaction("Deposit", amount);

            Console.WriteLine("Deposit successful!");
            Console.WriteLine($"Updated Balance: Rs. {balance:F2}");
            Console.WriteLine($"Customer Category: {GetCustomerCategory()}");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else if (!VerifyPin())
        {
            Console.WriteLine("Withdrawal cancelled because PIN verification failed.");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be greater than zero.");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine($"Maximum withdrawal limit is Rs. {MAXIMUM_WITHDRAWAL:F2}.");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance. Minimum balance of Rs. 500 must be maintained.");
        }
        else
        {
            UpdateBalance(ref balance, -amount);
            AddTransaction("Withdrawal", amount);

            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine($"Remaining Balance: Rs. {balance:F2}");
        }
    }

    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active.");
        }
        else if (accountNumber == receiver.accountNumber)
        {
            Console.WriteLine("Cannot transfer money to the same account.");
        }
        else if (!VerifyPin())
        {
            Console.WriteLine("Transfer cancelled because PIN verification failed.");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be greater than zero.");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Transfer exceeds the maximum transaction limit.");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance for transfer.");
        }
        else
        {
            UpdateBalance(ref balance, -amount);
            UpdateBalance(ref receiver.balance, amount);

            AddTransaction("Transfer Sent", amount);
            receiver.AddTransaction("Transfer Received", amount);

            Console.WriteLine("Transfer successful!");
            Console.WriteLine($"Your Balance: Rs. {balance:F2}");
            Console.WriteLine($"Receiver Balance: Rs. {receiver.balance:F2}");
        }
    }

    public void CheckBalance()
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
            return;
        }

        Console.WriteLine($"Available Balance: Rs. {balance:F2}");
    }

    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n========== ACCOUNT DETAILS ==========");
        Console.WriteLine($"Bank Name       : {bankName}");
        Console.WriteLine($"Account Number  : {accountNumber}");
        Console.WriteLine($"Account Holder  : {accountHolderName}");
        Console.WriteLine($"Age             : {age}");
        Console.WriteLine($"Gender          : {gender}");
        Console.WriteLine($"Account Type    : {accountType}");
        Console.WriteLine($"Balance         : Rs. {balance:F2}");
        Console.WriteLine($"Account Created : {accountCreatedDate}");
        Console.WriteLine($"Account Status  : {(isActive ? "Active" : "Inactive")}");
        Console.WriteLine($"Category        : {GetCustomerCategory()}");
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
            return;
        }

        foreach (Transaction transaction in transactions)
        {
            transaction.DisplayTransaction();
        }
    }

    public decimal CalculateInterest()
    {
        decimal rate = accountType switch
        {
            "Savings" => 0.04m,
            "Current" => 0.00m,
            "Salary" => 0.035m,
            _ => 0.00m
        };

        decimal amount = balance;

        for (int year = 1; year <= 5; year++)
        {
            amount *= 1 + rate;
        }

        decimal interest = amount - balance;

        Console.WriteLine("\n========== INTEREST CALCULATION ==========");
        Console.WriteLine($"Account Type       : {accountType}");
        Console.WriteLine($"Interest Rate      : {rate * 100}%");
        Console.WriteLine($"Current Balance    : Rs. {balance:F2}");
        Console.WriteLine($"Interest after 5 years: Rs. {interest:F2}");
        Console.WriteLine($"Future Balance     : Rs. {amount:F2}");

        return interest;
    }

    public string GetCustomerCategory()
    {
        if (balance >= 100000)
        {
            return "Platinum";
        }
        else if (balance >= 50000)
        {
            return "Gold";
        }
        else if (balance >= 10000)
        {
            return "Silver";
        }
        else
        {
            return "Regular";
        }
    }

    public bool VerifyPin()
    {
        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter your 4-digit PIN: ");
            string enteredPin = Console.ReadLine() ?? "";

            if (enteredPin == accountPin)
            {
                return true;
            }

            attempts++;
            Console.WriteLine($"Incorrect PIN. Attempts remaining: {3 - attempts}");
        }

        Console.WriteLine("Maximum attempts reached.");
        return false;
    }

    private void AddTransaction(string type, decimal amount)
    {
        Transaction transaction = new(
            nextTransactionId++,
            type,
            amount,
            balance
        );

        transactions.Add(transaction);
        totalTransactions++;
    }

    public static void DisplayBankName()
    {
        Console.WriteLine($"\nWelcome to {bankName}");
    }

    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n========== BANK STATISTICS ==========");
        Console.WriteLine($"Bank Name             : {bankName}");
        Console.WriteLine($"Total Accounts Created: {totalAccounts}");
        Console.WriteLine($"Total Transactions    : {totalTransactions}");
    }

    public static bool ValidateAccountNumber(long number)
    {
        return number >= 1000000000L && number <= 9999999999L;
    }

    public static decimal CalculateAnnualInterest(decimal principal, decimal rate)
    {
        return principal * rate / 100;
    }

    public static void UpdateBalance(ref decimal currentBalance, decimal amount)
    {
        currentBalance += amount;
    }

    public static void CalculateLoanDetails(
        decimal principal,
        decimal annualRate,
        int years,
        out decimal interest,
        out decimal totalAmount)
    {
        interest = principal * annualRate * years / 100;
        totalAmount = principal + interest;
    }

    public static int ReadInteger(string message, int minimum, int maximum)
    {
        int value;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out value) ||
               value < minimum || value > maximum)
        {
            Console.Write($"Enter a number between {minimum} and {maximum}: ");
        }

        return value;
    }
}

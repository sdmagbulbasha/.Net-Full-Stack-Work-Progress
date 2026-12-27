
namespace BankingManagement;

public class Transaction
{
    public int TransactionId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal TransactionAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal RemainingBalance { get; set; }

    public Transaction(
        int transactionId,
        string transactionType,
        decimal transactionAmount,
        decimal remainingBalance)
    {
        TransactionId = transactionId;
        TransactionType = transactionType;
        TransactionAmount = transactionAmount;
        TransactionDate = DateTime.Now;
        RemainingBalance = remainingBalance;
    }

    public void DisplayTransaction()
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Transaction ID    : {TransactionId}");
        Console.WriteLine($"Transaction Type  : {TransactionType}");
        Console.WriteLine($"Amount            : Rs. {TransactionAmount:F2}");
        Console.WriteLine($"Date              : {TransactionDate}");
        Console.WriteLine($"Remaining Balance : Rs. {RemainingBalance:F2}");
    }
}

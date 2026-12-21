namespace NationalBank.Models;

public class Account
{
    public string AccountNumber { get; set; } = null!;  // PK
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }
    public decimal CurrentBalance { get; set; }

    // Account M ---- 1 Branch (Belong) - mandatory
    public string BranchCode { get; set; } = null!;
    public Branch Branch { get; set; } = null!;

    // Account M ---- M Customer (Have)
    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

    // Account 1 ---- M Transaction (Related)
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    /// <summary>
    /// Business rule: deposits increase the balance;
    /// withdrawals, payments and (outgoing) transfers decrease it.
    /// </summary>
    public void ApplyTransaction(Transaction t)
    {
        CurrentBalance += t.TransactionType == TransactionType.Deposit ? t.Amount : -t.Amount;
    }
}

namespace NationalBank.Models;

public class Customer
{
    public int Id { get; set; }                         // PK
    public string FullName { get; set; } = null!;
    public string NationalId { get; set; } = null!;     // unique
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Address { get; set; } = null!;
    public CustomerType CustomerType { get; set; }

    // Customer M ---- M Account through CustomerAccount (Have)
    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
}

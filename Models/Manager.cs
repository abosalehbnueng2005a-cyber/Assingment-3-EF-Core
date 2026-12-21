namespace NationalBank.Models;

public class Manager
{
    public int Id { get; set; }                         // PK
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime HireDate { get; set; }

    // FK to Branch (one-to-one, a manager runs exactly one branch)
    public string BranchCode { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
}

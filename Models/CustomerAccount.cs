namespace NationalBank.Models;

/// <summary>
/// Join entity for the many-to-many "Have" relationship.
/// Carries the relationship attributes from the ER diagram.
/// </summary>
public class CustomerAccount
{
    public int CustomerId { get; set; }                 // part of composite PK
    public Customer Customer { get; set; } = null!;

    public string AccountNumber { get; set; } = null!;  // part of composite PK
    public Account Account { get; set; } = null!;

    public DateTime OwnershipStartDate { get; set; }
    public OwnershipType OwnershipType { get; set; }
    public AccountStatus AccountStatus { get; set; }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> b)
    {
        // Composite PK: one row per (customer, account) pair
        b.HasKey(x => new { x.CustomerId, x.AccountNumber });

        b.Property(x => x.AccountNumber).HasMaxLength(20);
        b.Property(x => x.OwnershipStartDate).HasColumnType("date");
        b.Property(x => x.OwnershipType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.AccountStatus).HasConversion<string>().HasMaxLength(20);

        // Customer 1 --- M CustomerAccount
        b.HasOne(x => x.Customer)
         .WithMany(c => c.CustomerAccounts)
         .HasForeignKey(x => x.CustomerId)
         .OnDelete(DeleteBehavior.Cascade);

        // Account 1 --- M CustomerAccount
        b.HasOne(x => x.Account)
         .WithMany(a => a.CustomerAccounts)
         .HasForeignKey(x => x.AccountNumber)
         .OnDelete(DeleteBehavior.Cascade);

        // ---- Seed data ----
        b.HasData(
            new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipStartDate = new DateTime(2023, 2, 1),  OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipStartDate = new DateTime(2023, 6, 10), OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active }
        );
    }
}

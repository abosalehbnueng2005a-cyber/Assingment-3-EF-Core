using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> b)
    {
        b.HasKey(x => x.AccountNumber);
        b.Property(x => x.AccountNumber).HasMaxLength(20);
        b.Property(x => x.AccountType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.OpeningDate).HasColumnType("date");
        b.Property(x => x.CurrentBalance).HasPrecision(18, 2).HasDefaultValue(0m);

        // Branch 1 --- M Account (Belong): every account must belong to exactly one branch.
        b.HasOne(x => x.Branch)
         .WithMany(br => br.Accounts)
         .HasForeignKey(x => x.BranchCode)
         .IsRequired()
         .OnDelete(DeleteBehavior.Restrict);

        // ---- Seed data ----
        b.HasData(
            new Account { AccountNumber = "2001-CUR", AccountType = AccountType.Current,  OpeningDate = new DateTime(2023, 2, 1),  CurrentBalance = 15400m,  BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", AccountType = AccountType.Business, OpeningDate = new DateTime(2023, 6, 10), CurrentBalance = 120000m, BranchCode = "ALX-01" }
        );
    }
}

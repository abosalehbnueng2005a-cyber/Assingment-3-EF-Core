using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> b)
    {
        b.HasKey(x => x.TransactionNumber);
        b.Property(x => x.TransactionDate).HasColumnType("datetime2");
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Note).HasMaxLength(250);
        b.Property(x => x.AccountNumber).HasMaxLength(20);

        // Account 1 --- M Transaction (Related). Restrict: history must never vanish
        // silently when an account is deleted (statements must always be reproducible).
        b.HasOne(x => x.Account)
         .WithMany(a => a.Transactions)
         .HasForeignKey(x => x.AccountNumber)
         .IsRequired()
         .OnDelete(DeleteBehavior.Restrict);

        // ---- Seed data (opening deposits that match the seeded balances) ----
        b.HasData(
            new Transaction { TransactionNumber = 1, TransactionDate = new DateTime(2023, 2, 1),  Amount = 15400m,  TransactionType = TransactionType.Deposit, Note = "Opening deposit", AccountNumber = "2001-CUR" },
            new Transaction { TransactionNumber = 2, TransactionDate = new DateTime(2023, 6, 10), Amount = 120000m, TransactionType = TransactionType.Deposit, Note = "Opening deposit", AccountNumber = "3000-BUS" }
        );
    }
}

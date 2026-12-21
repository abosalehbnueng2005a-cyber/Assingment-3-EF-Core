using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(100);
        b.Property(x => x.NationalId).IsRequired().HasMaxLength(20);
        b.Property(x => x.DateOfBirth).HasColumnType("date");
        b.Property(x => x.Email).IsRequired().HasMaxLength(150);
        b.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
        b.Property(x => x.Address).IsRequired().HasMaxLength(250);
        b.Property(x => x.CustomerType).HasConversion<string>().HasMaxLength(20);

        // A person/organisation is registered once, even if they use many branches.
        b.HasIndex(x => x.NationalId).IsUnique();

        // ---- Seed data ----
        b.HasData(
            new Customer { Id = 1, FullName = "Ahmed Ali",       NationalId = "29001011234567", DateOfBirth = new DateTime(1990, 1, 1),  Email = "ahmed.ali@gmail.com",     PhoneNumber = "01011112222", Address = "10 Nasr City, Cairo",   CustomerType = CustomerType.Individual },
            new Customer { Id = 2, FullName = "Nile Trading LLC", NationalId = "30505051234567", DateOfBirth = new DateTime(1985, 5, 5),  Email = "info@niletrading.com",    PhoneNumber = "01022223333", Address = "77 Smouha, Alexandria", CustomerType = CustomerType.Business }
        );
    }
}

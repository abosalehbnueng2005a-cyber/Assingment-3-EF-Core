using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> b)
    {
        b.HasKey(x => x.Code);
        b.Property(x => x.Code).HasMaxLength(10);
        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.Address).IsRequired().HasMaxLength(250);
        b.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);

        // ---- Seed data ----
        b.HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch",  Address = "12 Tahrir Square, Downtown, Cairo",       PhoneNumber = "0225791234" },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch",  Address = "45 Corniche Road, Alexandria",            PhoneNumber = "0334812345" },
            new Branch { Code = "GIZ-01", Name = "Giza Branch",        Address = "8 Pyramids Street, Giza",                 PhoneNumber = "0233851234" },
            new Branch { Code = "ASW-01", Name = "Aswan Branch",       Address = "3 Nile Corniche, Aswan",                  PhoneNumber = "0972301234" }
        );
    }
}

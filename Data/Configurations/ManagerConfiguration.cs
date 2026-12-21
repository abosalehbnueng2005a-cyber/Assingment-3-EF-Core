using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBank.Models;

namespace NationalBank.Data.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(100);
        b.Property(x => x.Email).IsRequired().HasMaxLength(150);
        b.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
        b.Property(x => x.HireDate).HasColumnType("date");
        b.HasIndex(x => x.Email).IsUnique();

        // Branch 1 --- 1 Manager (Manage). The FK lives on Manager;
        // EF creates a UNIQUE index on BranchCode so a branch can't have two managers.
        b.HasOne(x => x.Branch)
         .WithOne(br => br.Manager)
         .HasForeignKey<Manager>(x => x.BranchCode)
         .IsRequired()
         .OnDelete(DeleteBehavior.Restrict);

        // ---- Seed data ----
        b.HasData(
            new Manager { Id = 1, FullName = "Khaled Mostafa", Email = "khaled.mostafa@nationalbank.com", PhoneNumber = "01001112233", HireDate = new DateTime(2015, 3, 1),  BranchCode = "CAI-01" },
            new Manager { Id = 2, FullName = "Salma Hassan",   Email = "salma.hassan@nationalbank.com",   PhoneNumber = "01012223344", HireDate = new DateTime(2018, 9, 15), BranchCode = "ALX-01" },
            new Manager { Id = 3, FullName = "Omar Farouk",    Email = "omar.farouk@nationalbank.com",    PhoneNumber = "01123334455", HireDate = new DateTime(2020, 1, 10), BranchCode = "GIZ-01" },
            new Manager { Id = 4, FullName = "Mariam Adel",    Email = "mariam.adel@nationalbank.com",    PhoneNumber = "01234445566", HireDate = new DateTime(2022, 6, 5),  BranchCode = "ASW-01" }
        );
    }
}

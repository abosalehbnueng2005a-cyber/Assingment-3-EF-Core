# National Bank - EF Core Code-First Data Layer

ASP.NET course, EF Core Assignment 4. .NET 10, EF Core 10, SQL Server (LocalDB).

## How to run
1. Open the folder in Visual Studio Community (or any editor) and restore packages.
2. Create the migration and the database:

   Package Manager Console:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   or the CLI:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
3. `dotnet run` (the app also calls `Database.Migrate()` on start, so step 2's
   `Update-Database` is optional once the migration exists).

The connection string is in `Data/BankContext.cs`. Change it if you don't use LocalDB.

## ER diagram -> classes
| ER element | Class / table | Notes |
|---|---|---|
| Branch (Code PK) | `Branch` | string PK |
| Manager | `Manager` | FK `BranchCode`, unique index -> 1:1 with Branch (Manage) |
| Customer | `Customer` | unique `NationalId` |
| Account (AccountNumber PK) | `Account` | FK `BranchCode` required (Belong, 1:M) |
| Have (M:M with attributes) | `CustomerAccount` | composite PK (CustomerId, AccountNumber) + OwnershipStartDate, OwnershipType, AccountStatus |
| Transaction | `Transaction` | FK `AccountNumber` required (Related, 1:M) |

The diagram's typos were fixed in code: `OpeingDate` -> `OpeningDate`, `Belong` is the relationship name only.

## Business rules covered
- One manager per branch, one branch per account (required FKs, `DeleteBehavior.Restrict`).
- Joint accounts via the `CustomerAccount` join entity; menu option 2 verifies the branch and customer exist, and re-using an existing account number adds a co-holder.
- Transaction history is never cascade-deleted. `Account.ApplyTransaction` implements: deposit increases balance; withdrawal, payment and transfer (outgoing) decrease it.
- Enums are stored as readable strings; money is `decimal(18,2)`.

## Seed data (HasData in `Data/Configurations`)
4 branches + 4 managers (required), plus 2 customers, 2 accounts, 2 ownership links and 2 opening deposits so option 5 has something to show.

## Menu
1 Add customer, 2 Open account, 3 Update account status, 4 Remove account from customer, 5 List customers, 0 Exit.
All inputs are validated and re-prompted; every operation ends with "Press any key to return to the menu...".
Option 4 deletes the `CustomerAccount` row; if that was the last owner and the account has no transactions, the account is removed too (as in the sample output).

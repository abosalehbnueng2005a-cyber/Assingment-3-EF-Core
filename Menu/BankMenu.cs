using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NationalBank.Data;
using NationalBank.Helpers;
using NationalBank.Models;

namespace NationalBank.Menu;

public class BankMenu
{
    private readonly BankContext _db;

    private static readonly Regex EmailRx    = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRx    = new(@"^\+?\d{7,15}$", RegexOptions.Compiled);
    private static readonly Regex NationalRx = new(@"^\d{10,14}$", RegexOptions.Compiled);
    private static readonly Regex AccNumRx   = new(@"^[A-Za-z0-9\-]{3,20}$", RegexOptions.Compiled);

    public BankMenu(BankContext db) => _db = db;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("    National Bank - Management");
            Console.WriteLine("==========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("------------------------------------------");
            Console.Write("  Enter choice: ");

            var choice = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            if (choice == "0")
            {
                ConsoleHelper.Info("Closing connection... Goodbye!");
                _db.Database.CloseConnection();
                return;
            }

            try
            {
                switch (choice)
                {
                    case "1": AddCustomer(); break;
                    case "2": OpenAccount(); break;
                    case "3": UpdateAccountStatus(); break;
                    case "4": RemoveAccountFromCustomer(); break;
                    case "5": ListCustomers(); break;
                    default:  ConsoleHelper.Error("Invalid choice. Please enter a number from the menu."); break;
                }
            }
            catch (DbUpdateException ex)
            {
                ConsoleHelper.Error("Database error: " + (ex.InnerException?.Message ?? ex.Message));
                _db.ChangeTracker.Clear();      // drop the failed changes so later operations start clean
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error("Unexpected error: " + ex.Message);
                _db.ChangeTracker.Clear();
            }

            ConsoleHelper.Pause();
        }
    }

    // ---------------------------------------------------------------- 1
    private void AddCustomer()
    {
        Console.WriteLine("--- Add New Customer ---");
        var name = ConsoleHelper.ReadRequired("Full Name");

        string nationalId;
        while (true)
        {
            nationalId = ConsoleHelper.ReadMatching("National ID", NationalRx, "National ID must be 10 to 14 digits.");
            if (_db.Customers.Any(c => c.NationalId == nationalId))
            {
                ConsoleHelper.Error("A customer with this National ID is already registered.");
                continue;
            }
            break;
        }

        var dob     = ConsoleHelper.ReadPastDate("Date of Birth");
        var email   = ConsoleHelper.ReadMatching("Email", EmailRx, "Invalid email address (example: name@mail.com).");
        var phone   = ConsoleHelper.ReadMatching("Phone", PhoneRx, "Phone must be 7 to 15 digits (an optional leading + is allowed).");
        var address = ConsoleHelper.ReadRequired("Address", 250);
        var type    = ConsoleHelper.ReadEnum<CustomerType>("Customer Type");

        var customer = new Customer
        {
            FullName = name,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = type
        };

        _db.Customers.Add(customer);
        _db.SaveChanges();

        Console.WriteLine();
        ConsoleHelper.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    // ---------------------------------------------------------------- 2
    private void OpenAccount()
    {
        Console.WriteLine("--- Open New Account ---");
        var accNumber  = ConsoleHelper.ReadMatching("Account Number", AccNumRx, "Account number must be 3-20 letters, digits or dashes.");
        var accType    = ConsoleHelper.ReadEnum<AccountType>("Account Type");
        var branchCode = ConsoleHelper.ReadRequired("Branch Code", 10).ToUpperInvariant();
        var customerId = ConsoleHelper.ReadInt("Customer Id");
        var role       = ConsoleHelper.ReadEnum<OwnershipType>("Ownership Role");

        ConsoleHelper.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        if (!_db.Branches.Any(b => b.Code == branchCode))
        {
            ConsoleHelper.Error($"Branch '{branchCode}' does not exist.");
            return;
        }
        if (!_db.Customers.Any(c => c.Id == customerId))
        {
            ConsoleHelper.Error($"Customer #{customerId} is not registered. Add the customer first (option 1).");
            return;
        }

        var account = _db.Accounts
            .Include(a => a.CustomerAccounts)
            .FirstOrDefault(a => a.AccountNumber == accNumber);

        if (account is null)
        {
            // Brand-new account: it must start with a primary holder.
            if (role != OwnershipType.Primary)
            {
                ConsoleHelper.Error("A new account must be opened with a Primary owner. Open it as Primary first, then add co-holders.");
                return;
            }

            account = new Account
            {
                AccountNumber = accNumber,
                AccountType = accType,
                BranchCode = branchCode,
                OpeningDate = DateTime.Today,
                CurrentBalance = 0m
            };
            _db.Accounts.Add(account);
        }
        else
        {
            // Account already exists -> this is a joint account: add another owner.
            if (account.BranchCode != branchCode)
            {
                ConsoleHelper.Error($"Account '{accNumber}' already exists in branch '{account.BranchCode}'.");
                return;
            }
            if (account.CustomerAccounts.Any(ca => ca.CustomerId == customerId))
            {
                ConsoleHelper.Error($"Customer #{customerId} already owns account '{accNumber}'.");
                return;
            }
            if (role == OwnershipType.Primary && account.CustomerAccounts.Any(ca => ca.OwnershipType == OwnershipType.Primary))
            {
                ConsoleHelper.Error($"Account '{accNumber}' already has a Primary owner. Choose CoHolder instead.");
                return;
            }
        }

        _db.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customerId,
            Account = account,
            OwnershipStartDate = DateTime.Today,
            OwnershipType = role,
            AccountStatus = AccountStatus.Active
        });
        _db.SaveChanges();

        ConsoleHelper.Success($"Account '{accNumber}' created and linked to customer {customerId} as {role} owner.");
    }

    // ---------------------------------------------------------------- 3
    private void UpdateAccountStatus()
    {
        Console.WriteLine("--- Update Account Status ---");
        var accNumber  = ConsoleHelper.ReadRequired("Account Number", 20);
        var customerId = ConsoleHelper.ReadInt("Customer Id");

        var link = _db.CustomerAccounts.Find(customerId, accNumber);
        if (link is null)
        {
            ConsoleHelper.Error($"Customer #{customerId} does not own account '{accNumber}'.");
            return;
        }

        var status = ConsoleHelper.ReadEnum<AccountStatus>("New Status");
        link.AccountStatus = status;
        _db.SaveChanges();

        ConsoleHelper.Success($"Status updated to {status}.");
    }

    // ---------------------------------------------------------------- 4
    private void RemoveAccountFromCustomer()
    {
        Console.WriteLine("--- Remove Account From Customer ---");
        var accNumber  = ConsoleHelper.ReadRequired("Account Number", 20);
        var customerId = ConsoleHelper.ReadInt("Customer Id");
        Console.WriteLine();

        var link = _db.CustomerAccounts.Find(customerId, accNumber);
        if (link is null)
        {
            ConsoleHelper.Error($"Customer #{customerId} does not own account '{accNumber}'.");
            return;
        }

        var wasPrimary = link.OwnershipType == OwnershipType.Primary;
        _db.CustomerAccounts.Remove(link);

        var otherOwners = _db.CustomerAccounts
            .Where(ca => ca.AccountNumber == accNumber && ca.CustomerId != customerId)
            .OrderBy(ca => ca.OwnershipStartDate)
            .ToList();

        string? extra = null;
        var removeAccount = false;

        if (otherOwners.Count == 0)
        {
            // Last owner: an account with no owner makes no sense -> remove it,
            // unless it has transaction history (statements must stay reproducible).
            if (_db.Transactions.Any(t => t.AccountNumber == accNumber))
            {
                extra = $"That was the last owner, but account '{accNumber}' has transaction history, so the account record was kept.";
            }
            else
            {
                var account = _db.Accounts.Find(accNumber);
                if (account is not null) _db.Accounts.Remove(account);
                removeAccount = true;
            }
        }
        else if (wasPrimary)
        {
            // Keep the "one primary owner" rule: promote the longest-standing co-holder.
            otherOwners[0].OwnershipType = OwnershipType.Primary;
            extra = $"Customer #{otherOwners[0].CustomerId} was promoted to Primary owner.";
        }

        _db.SaveChanges();

        ConsoleHelper.Success("  Ownership link deleted.");
        if (removeAccount) ConsoleHelper.Info($"      That was the last owner - account '{accNumber}' was also removed.");
        if (extra is not null) ConsoleHelper.Info("      " + extra);
    }

    // ---------------------------------------------------------------- 5
    private void ListCustomers()
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = _db.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("  (no customers)");
            return;
        }

        foreach (var c in customers)
        {
            Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

            if (c.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in c.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                var a = ca.Account;
                Console.WriteLine(
                    $"      {a.AccountNumber,-10} {a.AccountType,-9} Balance: {a.CurrentBalance,12:N2}   " +
                    $"{ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {a.Branch.Name}");
            }
        }
    }
}

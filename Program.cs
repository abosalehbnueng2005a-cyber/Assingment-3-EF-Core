using Microsoft.EntityFrameworkCore;
using NationalBank.Data;
using NationalBank.Helpers;
using NationalBank.Menu;

using var db = new BankContext();

try
{
    // Applies pending migrations (creates the database + seed data on first run).
    db.Database.Migrate();
}
catch (Exception ex)
{
    ConsoleHelper.Error("Could not connect to / create the database: " + ex.Message);
    ConsoleHelper.Error("Check the connection string in Data/BankContext.cs and that SQL Server LocalDB is installed.");
    return;
}

new BankMenu(db).Run();

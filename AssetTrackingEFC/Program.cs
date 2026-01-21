/* Asset Tracking with Entity Framework Core */

using AssetTrackingEFC;
using Microsoft.EntityFrameworkCore;

/*                  ************ WARNING: *************
 * This application will create a database called "assets". If you already have
 * a database with that name, it will be deleted and recreated. If you don't want 
 * this behavior, you can modify the code to use an existing database or create one 
 * with another name by changing the name of the database in MyDbContext.cs.
 * 
 */

/* Instructions to set up the database for the first time:
 * Step 1. Download and install the required NuGet packages:
 * - Microsoft.EntityFrameworkCore
 * - Microsoft.EntityFrameworkCore.SqlServer
 * - Microsoft.EntityFrameworkCore.Tools
 * 
 * Step 2. Apply migrations to create the database:
 * - Open the Package Manager Console and run the following commands:
 * - Update-Database
 * 
 * Step 3. Run the application to seed the database with initial data.
 */



using MyDbContext dbContext = new MyDbContext();

// Applying any pending migrations to the database and create the database if it does not exist
dbContext.Database.Migrate();

// Initializing the client to get exchange rates
ExchangeRateClient Client = new ExchangeRateClient();

// Fetching exchange rates with USD as the base currency
SpecificRates Rates = await Client.GetExchangeRatesWithBaseRateUSD();

// Seeding the database with initial data (only if it's empty)
try
{
    DbSeeder.Seed(dbContext, Rates);
    Console.WriteLine("Database seeded successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
}

// Querying and displaying the seeded data
var assetsWithOffices = dbContext.CompanyAssets
    .Include(a => a.Office)
    .ToList();

foreach (var asset in assetsWithOffices)
{
    Console.WriteLine($"Asset: {asset.ModelName}, Office: {asset.Office.Location}");
}
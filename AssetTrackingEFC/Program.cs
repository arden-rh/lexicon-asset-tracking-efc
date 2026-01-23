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

/* Instructions to set up and run the application:
 * 
 * 1. Clone the repository
 * 2. Open the solution in Visual Studio
 * 3. Ensure that the connection string in MyDbContext.cs is correct for your SQL Server instance
 * 4. Build the project (NuGet packages will restore automatically)
 * 5. Run the application
 *    - The database will be created automatically
 *    - Migrations will be applied automatically
 *    - Initial data will be seeded automatically
 * 
 * That's it! No manual database setup required.
 */

using MyDbContext dbContext = new MyDbContext();

// Applying any pending migrations to the database and create the database if it does not exist
dbContext.Database.Migrate();

// Initializing the client to get exchange rates
ExchangeRateClient Client = new ExchangeRateClient();

// Fetching exchange rates with USD as the base currency
SpecificRates Rates = await Client.GetExchangeRatesWithBaseRateUSD();

// Seeding the database with initial data (only if it's empty)
string SeedMessage = string.Empty;
try
{
    DbSeeder.Seed(dbContext, Rates);
    SeedMessage = "Database has been seeded successfully.";
}
catch (Exception ex)
{
    SeedMessage = $"Database seeding failed: {ex.Message}";
}

// Creating a repository instance
AssetRepository Repository = new AssetRepository(dbContext);

// Creating an asset manager instance
AssetManager AssetManager = new AssetManager(Repository);

bool running = true;
bool firstRun = true;

/* Main loop */
while (running)
{
    Console.Clear();
    if (firstRun)
    {
        firstRun = false;
        ConsoleUI.DisplayWelcomeMessage();
        Console.WriteLine(SeedMessage);
    }
    ConsoleUI.DisplayMainMenu();
    string choice = InputHelper.GetUserInput("Enter your choice: ");

    if (InputHelper.IsQuitCommand(choice))
    {
        running = false;
        ConsoleUI.DisplayExitMessage();
        continue;
    }

    if (string.IsNullOrWhiteSpace(choice))
    {
        ConsoleUI.DisplayInvalidOptionMessage();
        continue;
    }

    var Assets = Repository.GetAllAssets();
    var Offices = Repository.GetAllOffices();

    switch (choice)
    {
        case "1":
            // Show List of Company Assets
            Console.Clear();
            ConsoleUI.GetListOfAllCompanyAssets(Assets);
            ConsoleUI.DisplayListMenu();
            string listChoice = InputHelper.GetUserInput("Enter your choice: ");

            switch (listChoice)
            {
                case "1":
                    // logic here
                    continue;
                case "2":
                // logic here
                    continue;
                case "3":
                // logic here
                    continue;
                case "4":
                    // logic here
                    
                    continue;
                case "5":
                    ConsoleUI.HandleCompanyAssetMenu(AssetManager, Repository);
                    break;
                case "6":
                    break;

                // logic here
                case "Q":
                // Quit
                    running = false;
                    ConsoleUI.DisplayExitMessage();
                    break;

                default:
                    ConsoleUI.DisplayInvalidOptionMessage();
                    break;
            }
            break;

        case "2":
            // Company Office Menu
            ConsoleUI.HandleCompanyOfficeMenu(AssetManager, Repository);
            break;
        case "3":
            // Quit
            running = false;
            ConsoleUI.DisplayExitMessage();
            break;
        case "Q":
            // Quit
            running = false;
            ConsoleUI.DisplayExitMessage();
            break;
        default:
            ConsoleUI.DisplayInvalidOptionMessage();
            break;
    }
}

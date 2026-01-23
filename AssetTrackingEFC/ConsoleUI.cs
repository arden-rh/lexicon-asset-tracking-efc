/* Console UI */

/// <summary>
/// Class <c>ConsoleUI</c> provides methods for displaying information to the user and getting input.
/// </summary>

namespace AssetTrackingEFC
{
    public static class ConsoleUI
    {
        // Display welcome message with task counts
        public static void DisplayWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Asset Tracking Application");
            Console.WriteLine("*************************************************");
        }

        public static void DisplayExitMessage()
        {
            Utilities.PrintStatementInColor("\nThank you for using the Asset Tracking Application. Goodbye!", ConsoleColor.Green);
        }

        public static void DisplayInvalidOptionMessage()
        {
            Utilities.PrintStatementInColor("Invalid option. Please try again.", ConsoleColor.Red);
        }

        public static void DisplayReturnToMenuMessage(string prompt = "Quit")
        {
            Utilities.PrintStatementInColor($"\n{prompt}, returning to menu.", ConsoleColor.DarkCyan);
        }

        /* Menu Display */

        // Display the main menu options
        public static void DisplayMainMenu()
        {
            Console.WriteLine("Main Menu - Pick an option:");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkYellow);
            Utilities.WriteColoredKey("(1) Company Assets Page", "1", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(2) Company Office Page", "2", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(3) Quit", "3", ConsoleColor.DarkCyan);
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkYellow);
        }

        // Display the Company Asset menu options
        public static void DisplayCompanyAssetMenu()
        {
            Console.WriteLine("\nCompany Asset Menu - Pick an option:");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkMagenta);
            Utilities.WriteColoredKey("(1) Add a Company Asset", "1", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(2) Update a Company Asset", "2", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(3) Remove a Company Asset", "3", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(4) Return to Company Asset Page", "4", ConsoleColor.DarkCyan);
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkMagenta);
        }


        // Display the Company Office menu options
        public static void DisplayCompanyOfficesMenu(List<CompanyOffice> offices)
        {
            Console.WriteLine("\nCompany Office Menu - Pick an option:");
            Utilities.PrintStatementInColor("--------------------------------------", ConsoleColor.DarkMagenta);
            for (int i = 0; i < offices.Count; i++)
            {
                var office = offices[i];
                Utilities.WriteColoredKey($"({i + 1}) Display Summary for {office.Location}", (i + 1).ToString(), ConsoleColor.DarkCyan);
            }
            Utilities.WriteColoredKey("(4) Return to Main Menu", "4", ConsoleColor.DarkCyan);
            Utilities.PrintStatementInColor("--------------------------------------", ConsoleColor.DarkMagenta);
        }

        // Display the list menu options
        public static void DisplayListMenu()
        {
            Console.WriteLine("\nCompany Asset List Menu - Pick an option:");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkBlue);
            Utilities.WriteColoredKey("(1) Show Assets sorted by Date", "1", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(2) Show only Yellow Assets", "2", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(3) Show only Red Assets", "3", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(4) Show Assets sorted by Office (Reset View)", "4", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(5) Add, Update or Delete Assets", "5", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(6) Return to Main Menu", "6", ConsoleColor.DarkCyan);
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkBlue);
        }

        // Display the Company Office menu options
        public static void DisplayOfficeMenu()
        {
            Console.WriteLine("\nCompany Office Menu - Pick an option:");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkBlue);
            Utilities.WriteColoredKey("(1) Add New Company Asset", "1", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(2) Update a Company Asset", "2", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(3) Remove a Company Asset", "3", ConsoleColor.DarkCyan);
            Utilities.WriteColoredKey("(4) Return to Offices Page", "4", ConsoleColor.DarkCyan);
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.DarkBlue);
        }

        /* Company Asset Menu */

        public static void HandleCompanyAssetMenu(AssetManager assetManager, AssetRepository repository)
        {
            bool inListMenu = true;
            var assets = repository.GetAllAssets();

            while (inListMenu)
            {
                Console.Clear();
                GetListOfAllCompanyAssets(assets);
                DisplayListMenu();

                string listMenuChoice = InputHelper.GetUserInput("Enter your choice: ");
                if (InputHelper.IsQuitCommand(listMenuChoice))
                {
                    return;
                }

                switch (listMenuChoice)
                {
                    case "1":
                        // Sort by Purchase Date
                        assets = repository.GetAssetsSortedByPurchaseDate();
                        break;
                    case "2":
                        // Filter to show only Yellow Assets
                        assets = repository.GetAllAssets().Where(a => Utilities.CalculateEndOfLife(a.PurchaseDate) == "Yellow").ToList();
                        break;
                    case "3":
                        // Filter to show only Red Assets
                        assets = repository.GetAllAssets().Where(a => Utilities.CalculateEndOfLife(a.PurchaseDate) == "Red").ToList();
                        break;
                    case "4":
                        assets = repository.GetAllAssets(); // Reset to default view (sorted by Office then Date)
                        break;
                    case "5":
                        HandleAssetManipulationMenu(assetManager, repository);
                        assets = repository.GetAllAssets(); // Refresh the asset list after manipulation
                        break;
                    case "6":
                        inListMenu = false;
                        break;
                    default:
                        DisplayInvalidOptionMessage();
                        InputHelper.PressKeyToContinue();
                        break;
                }
            }
        }

        /* Asset Manipulation Menu */

        public static void HandleAssetManipulationMenu(AssetManager assetManager, AssetRepository repository)
        {
            bool inAssetMenu = true;

            while (inAssetMenu)
            {
                Console.Clear();

                var assets = repository.GetAllAssets();

                GetListOfAllCompanyAssets(assets, true);
                DisplayCompanyAssetMenu();
                string assetMenuChoice = InputHelper.GetUserInput("Enter your choice: ");

                if (InputHelper.IsQuitCommand(assetMenuChoice))
                {
                    return;
                }

                switch (assetMenuChoice)
                {
                    case "1":
                        assetManager.AddCompanyAsset();
                        break;
                    case "2":
                        assetManager.UpdateCompanyAsset();
                        break;
                    case "3":
                        assetManager.RemoveCompanyAsset();
                        break;
                    case "4":
                        inAssetMenu = false;
                        break;
                    default:
                        DisplayInvalidOptionMessage();
                        InputHelper.PressKeyToContinue();
                        break;
                }
            }
        }

        /* Company Office Menu */

        public static void HandleCompanyOfficeMenu(AssetManager assetManager, AssetRepository repository)
        {
            bool inOfficeMenu = true;

            while (inOfficeMenu)
            {
                var offices = repository.GetAllOffices();

                Console.Clear();
                GetListOfCompanyOffices(offices);
                DisplayCompanyOfficesMenu(offices);

                string officeChoice = InputHelper.GetUserInput("Enter your choice: ");

                if (InputHelper.IsQuitCommand(officeChoice))
                {
                    return;
                }

                switch (officeChoice)
                {
                    case "1":
                    case "2":
                    case "3":
                        int officeIndex = int.Parse(officeChoice) - 1;
                        if (officeIndex >= 0 && officeIndex < offices.Count)
                        {
                            HandleSelectedOfficeMenu(assetManager, repository, offices[officeIndex]);
                        }
                        else
                        {
                            DisplayInvalidOptionMessage();
                            InputHelper.PressKeyToContinue();
                        }
                        break;
                    case "4":
                        inOfficeMenu = false;
                        break;
                    default:
                        DisplayInvalidOptionMessage();
                        InputHelper.PressKeyToContinue();
                        break;
                }
            }
        }

        private static void HandleSelectedOfficeMenu(AssetManager assetManager, AssetRepository repository, CompanyOffice selectedOffice)
        {
            bool inSelectedOfficeMenu = true;

            while (inSelectedOfficeMenu)
            {
                var refreshedOffice = repository.GetOfficeById(selectedOffice.OfficeId);
                Console.Clear();
                DisplayOfficeSummary(refreshedOffice);
                GetListOfOfficeAssetsByOffice(refreshedOffice.Assets, refreshedOffice);
                DisplayOfficeMenu();

                string officeMenuChoice = InputHelper.GetUserInput("Enter your choice: ");

                if (InputHelper.IsQuitCommand(officeMenuChoice))
                {
                    return;
                }

                switch (officeMenuChoice)
                {
                    case "1":
                        assetManager.AddCompanyAssetToOffice(selectedOffice);
                        break;
                    case "2":
                        assetManager.UpdateCompanyAsset();
                        break;
                    case "3":
                        assetManager.RemoveCompanyAsset();
                        break;
                    case "4":
                        inSelectedOfficeMenu = false;
                        break;
                    default:
                        DisplayInvalidOptionMessage();
                        InputHelper.PressKeyToContinue();
                        break;
                }
            }
        }

        /* Display lists of Company Offices and Assets */

        // Display a formatted list of all company offices
        public static void GetListOfCompanyOffices(List<CompanyOffice> offices)
        {
            Console.WriteLine("List of Company Offices:");
            Console.WriteLine("------------------------\n");
            Console.WriteLine($"{"Location",-15}{"Currency",-12}{"Exchange Rate",-15}{"Asset Count",-14}{"Total Value in USD",-22}{"Total Value in Local Currency",-30}");
            Console.WriteLine($"{"--------",-15}{"--------",-12}{"-------------",-15}{"-----------",-14}{"------------------",-22}{"-----------------------------",-30}");

            foreach (var office in offices)
            {
                // Format decimals to 2 decimal places
                string exchangeRate = office.ExchangeRate.ToString("F2");
                string totalValueInUSD = office.TotalValueInUSD.ToString("F2");
                string totalValueInLocalCurrency = office.TotalValueInLocalCurrency.ToString("F2");
                Console.WriteLine($"{office.Location,-15}{office.CurrencyCode,-12}{exchangeRate,-15}{office.AssetCount,-14}{totalValueInUSD,-22}{totalValueInLocalCurrency,-30}");
            }
        }

        // Display a formatted list of all company assets
        public static void GetListOfAllCompanyAssets(List<CompanyAsset> assets, bool showIds = false, string sortBy = "Category")
        {

            if (assets.Count == 0)
            {
                Utilities.PrintStatementInColor("No Assets to display.", ConsoleColor.Yellow);
                return;
            }

            if (showIds)
            {
                Console.WriteLine("List of Company Assets (with IDs):");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"{"ID",-5}{"Category",-12}{"Brand",-11}{"Model",-19} {"Office",-13}{"Purchase Date",-15}{"Price in USD",-15}{"Currency",-12}{"Local price today",-15}");
                Console.WriteLine($"{"---",-5}{"--------",-12}{"-----",-11}{"-----",-20}{"------",-13}{"-------------",-15}{"------------",-15}{"--------",-12}{"-----------------",-15}");
            }
            else
            {
                Console.WriteLine("List of Company Assets:");
                Console.WriteLine("------------------------");
                Console.WriteLine($"{"Category",-12}{"Brand",-11}{"Model",-19} {"Office",-13}{"Purchase Date",-15}{"Price in USD",-15}{"Currency",-12}{"Local price today",-15}");
                Console.WriteLine($"{"--------",-12}{"-----",-11}{"-----",-20}{"------",-13}{"-------------",-15}{"------------",-15}{"--------",-12}{"-----------------",-15}");
            }

            // Display each asset's details
            foreach (var asset in assets)
            {

                // Format decimals to 2 decimal places
                string priceInUSD = asset.PriceInUSD.ToString("F2");
                string priceInLocalCurrency = asset.PriceInLocalCurrency.ToString("F2");

                // Format date to yyyy-MM-dd
                string purchaseDate = asset.PurchaseDate.ToString("yyyy-MM-dd");

                if (Utilities.CalculateEndOfLife(asset.PurchaseDate) == "Red")
                {
                    if (showIds)
                        Utilities.PrintStatementInColor($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Red);
                    else
                        Utilities.PrintStatementInColor($"{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Red);
                }
                else if (Utilities.CalculateEndOfLife(asset.PurchaseDate) == "Yellow")
                {
                    if (showIds)
                        Utilities.PrintStatementInColor($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Yellow);
                    else
                        Utilities.PrintStatementInColor($"{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Yellow);
                }
                else
                {
                    if (showIds)
                        Console.WriteLine($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}");
                    else
                        Console.WriteLine($"{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{asset.Office.Location,-13}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}");
                }
            }
        }

        // Display a formatted list of company assets for a specific office
        public static void GetListOfOfficeAssetsByOffice(List<CompanyAsset> assets, CompanyOffice office)
        {
            
            if (assets.Count == 0)
            {
                Console.WriteLine($"No assets found for office ID {office.OfficeId}.");
                return;
            }

            Console.WriteLine($"List of Company Assets:");
            Console.WriteLine("-----------------------");
            Console.WriteLine($"{"ID",-5}{"Category",-12}{"Brand",-11}{"Model",-19} {"Purchase Date",-15}{"Price in USD",-15}{"Currency",-12}{"Local price today",-15}");
            Console.WriteLine($"{"---",-5}{"--------",-12}{"-----",-11}{"-----",-20}{"-------------",-15}{"------------",-15}{"--------",-12}{"-----------------",-15}");

            foreach (var asset in assets)
            {
                // Format decimals to 2 decimal places
                string priceInUSD = asset.PriceInUSD.ToString("F2");
                string priceInLocalCurrency = asset.PriceInLocalCurrency.ToString("F2");
                // Format date to yyyy-MM-dd
                string purchaseDate = asset.PurchaseDate.ToString("yyyy-MM-dd");

                if (Utilities.CalculateEndOfLife(asset.PurchaseDate) == "Red")
                {
                    Utilities.PrintStatementInColor($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Red);

                }
                else if (Utilities.CalculateEndOfLife(asset.PurchaseDate) == "Yellow")
                {
                    Utilities.PrintStatementInColor($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}", ConsoleColor.Yellow);
                }
                else
                {
                    Console.WriteLine($"{asset.Id,-5}{asset.Category,-12}{asset.BrandName,-11}{asset.ModelName,-20}{purchaseDate,-15}{priceInUSD,-15}{asset.Office.CurrencyCode,-12}{priceInLocalCurrency,-15}");

                }
            }
        }

        // Display a summary of a company office
        public static void DisplayOfficeSummary(CompanyOffice office)
        {
            Console.WriteLine($"Company Office Summary for {office.Location}:");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.Cyan);
            Console.WriteLine($"Total Amount of Assets: {office.AssetCount}");
            Console.WriteLine($"Total Value in USD: {office.TotalValueInUSD.ToString("F2")}");
            Console.WriteLine($"Total Value in Local Currency ({office.CurrencyCode}): {office.TotalValueInLocalCurrency.ToString("F2")}");
            Utilities.PrintStatementInColor("-------------------------------------------------", ConsoleColor.Cyan);
        }
    }
}

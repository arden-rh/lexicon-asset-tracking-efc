namespace AssetTrackingEFC
{
    public class AssetManager
    {
        private readonly AssetRepository _repository;

        public AssetManager(AssetRepository repository)
        {
            _repository = repository;
        }

        /* Company Asset Table operations */

        public void AddCompanyAsset()
        {
            var Offices = _repository.GetAllOffices();
            CompanyAsset NewAsset = GatherAssetDetails(Offices);

            if (NewAsset != null)
            {
                _repository.AddAsset(NewAsset);
                Utilities.PrintStatementInColor("\nNew Company Asset added successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void AddCompanyAssetToOffice(CompanyOffice office)
        {
            CompanyAsset NewAsset = GatherDetailsForCompanyAssetToOffice(office);

            if (NewAsset != null)
            {
                _repository.AddAsset(NewAsset);
                Utilities.PrintStatementInColor("\nNew Company Asset added successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void UpdateCompanyAsset()
        {
            var Offices = _repository.GetAllOffices();
            var Assets = _repository.GetAllAssets();
            CompanyAsset UpdatedAsset = GatherAssetDetailsToUpdate(Assets, Offices);

            if (UpdatedAsset != null)
            {
                _repository.UpdateAsset(UpdatedAsset);
                Utilities.PrintStatementInColor("\nCompany Asset updated successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void RemoveCompanyAsset()
        {
            var Assets = _repository.GetAllAssets();

            int AssetToRemoveId = HandleAssetToRemove();

            if (AssetToRemoveId < 0)
            {
                Utilities.PrintStatementInColor("\nThe asset could not be found, returning to menu.", ConsoleColor.Red);
            }

            CompanyAsset AssetToRemove = Assets.FirstOrDefault(a => a.Id == AssetToRemoveId);


            if (AssetToRemove != null)
            {
                _repository.RemoveAsset(AssetToRemoveId);
                Utilities.PrintStatementInColor($"\nThe Asset with ID {AssetToRemoveId} removed successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        /* Gather input from user */

        // Method to add an asset to the Company Asset Table
        private CompanyAsset GatherAssetDetails(List<CompanyOffice> offices)
        {
            Console.Clear();

            // Initialize variable to hold the new asset
            CompanyAsset NewAsset = new CompanyAsset();

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            Console.WriteLine("\nWhich kind of Company Asset would you like to add?");
            Console.WriteLine("1. Laptop | 2. Mobile ");

            /* Get asset details from user */
            // Get and validate category input, accepting both number and name
            string Category = InputHelper.GetValidatedStringInput("Enter a Category (number or name)", new List<string> { "1", "Laptop", "2", "Mobile" }, out bool isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                return null;
            }

            string BrandName = InputHelper.GetValidatedStringInput("Enter a Brand Name", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                return null;
            }

            string ModelName = InputHelper.GetValidatedStringInput("Enter a Model Name", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                return null;
            }

            // Get and validate purchase date, checking both format and if it's a future date
            DateTime PurchaseDate = InputHelper.GetValidatedDateTimeInput("Purchase Date", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                return null;
            }

            // Get and validate office
            bool isExistingOffice = false;
            CompanyOffice ChosenOffice = null;

            Console.WriteLine("Available Offices:");
            foreach (var office in offices)
            {
                Utilities.PrintStatementInColor($"Office ID: {office.OfficeId} | Location: {office.Location}", ConsoleColor.Gray);
            }

            do
            {
                bool isExistingOfficeName = false;
                bool isExistingOfficeId = false;

                string Office = InputHelper.GetValidatedStringInput("Enter an Office (name or id)", out isQuit);
                if (isQuit)
                {
                    Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                    return null;
                }

                // Check if the office exists
                isExistingOfficeName = offices.Any(o => o.Location.Equals(Office, StringComparison.OrdinalIgnoreCase));
                isExistingOfficeId = offices.Any(o => o.OfficeId.ToString() == Office);

                if (isExistingOfficeName)
                {
                    ChosenOffice = offices.First(o => o.Location.Equals(Office, StringComparison.OrdinalIgnoreCase));
                    isExistingOffice = true;
                }
                else if (isExistingOfficeId)
                {
                    ChosenOffice = offices.First(o => o.OfficeId.ToString() == Office);
                    isExistingOffice = true;
                }
                else
                {
                    Utilities.PrintStatementInColor("Office not found. Please enter a valid office.", ConsoleColor.Red);
                }

            } while (!isExistingOffice);


            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset Page", ConsoleColor.DarkCyan);
                return null;
            }

            // Get and validate product price
            decimal PriceInUSD = 0;
            decimal PriceInLocalCurrency = 0;
            bool isValidPrice = false;

            do
            {
                string PriceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(PriceInUSDInput, out PriceInUSD);
                if (isValidPrice)
                {
                    PriceInLocalCurrency = Utilities.GetPriceInLocalCurrency(PriceInUSD, ChosenOffice.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);

            // Check for quit command
            if (isQuit) return null;

            // Create the appropriate asset based on category

            string FormattedBrandName = string.Empty;

            if (Category == "Laptop" || Category == "1")
            {
                FormattedBrandName = Utilities.FormatStringInput(BrandName);
            }
            else
            {
                FormattedBrandName = BrandName;
            }

            NewAsset = new CompanyAsset
            {
                Category = Category,
                BrandName = FormattedBrandName,
                ModelName = Utilities.FormatStringInput(ModelName),
                PurchaseDate = PurchaseDate,
                PriceInUSD = PriceInUSD,
                PriceInLocalCurrency = PriceInLocalCurrency,
                OfficeId = ChosenOffice.OfficeId
            };

            return NewAsset;
        }

        // Update Company Asset
        private CompanyAsset GatherAssetDetailsToUpdate(List<CompanyAsset> assets, List<CompanyOffice> offices)
        {
            Utilities.PrintStatementInColor("Note that you cannot change the category of an asset, if it's wrong you need to delete it and create the asset from scratch.", ConsoleColor.DarkYellow);
            Utilities.PrintStatementInColor("\nYou can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            string AssetId = InputHelper.GetValidatedStringInput("Enter the Asset ID of the Company Asset you wish to update", out bool isQuit);

            if (isQuit) return null;

            int parsedAssetId = int.Parse(AssetId);

            if (parsedAssetId < 0)
            {
                Utilities.PrintStatementInColor("\nInvalid Asset ID entered. Returning to Menu.", ConsoleColor.Red);
                return null;
            }
            // Find the matching Asset
            CompanyAsset AssetToUpdate = assets.FirstOrDefault(a => a.Id == parsedAssetId);

            if (AssetToUpdate == null)
            {
                Utilities.PrintStatementInColor("Asset not found. Update cancelled.", ConsoleColor.Red);
                Utilities.PrintStatementInColor("Returning to the Menu.", ConsoleColor.Yellow);
                return null;
            }

            // Make it clear which Asset is being updated
            Utilities.PrintStatementInColor($"Updating Asset {AssetToUpdate.Id}", ConsoleColor.Blue);

            // Get new details for the Todo
            Console.WriteLine("Enter new details for the Asset (Press Enter to keep Current value)");
            Utilities.PrintStatementInColor("Type 'Q' at any time to return to the main menu.", ConsoleColor.Yellow);
            Console.WriteLine("-------------------------------------------------");

            string NewBrandName = InputHelper.GetValidatedStringInput("Enter a new Brand Name", AssetToUpdate.BrandName, out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Menu", ConsoleColor.DarkCyan);
                return null;
            }

            string NewModelName = InputHelper.GetValidatedStringInput("Enter a new Model Name", AssetToUpdate.ModelName, out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Menu", ConsoleColor.DarkCyan);
                return null;
            }

            DateTime NewPurchaseDate = InputHelper.GetValidatedDateTimeInput("Enter a new Purchase Date", AssetToUpdate.PurchaseDate, out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Menu", ConsoleColor.DarkCyan);
                return null;
            }

            string ChangeOfficeChoice = InputHelper.GetValidatedStringInput("Do you want to change which Company Office the Asset belongs to? Y / N", new List<string> { "Y", "N" }, out isQuit);

            CompanyOffice NewCompanyOffice = AssetToUpdate.Office;

            if (ChangeOfficeChoice == "Y")
            {
                Console.WriteLine("Available Offices:");
                foreach (var office in offices)
                {
                    Utilities.PrintStatementInColor($"Office ID: {office.OfficeId} | Location: {office.Location}", ConsoleColor.Gray);
                }

                Utilities.PrintStatementInColor($"Current Office: {AssetToUpdate.OfficeId}, {AssetToUpdate.Office.Location}", ConsoleColor.DarkGray);

                // Get and validate office
                bool isExistingOffice = false;
                CompanyOffice ChosenOffice = null;

                do
                {
                    bool isExistingOfficeName = false;
                    bool isExistingOfficeId = false;

                    string Office = InputHelper.GetValidatedStringInput("Enter a new Office (name or id)", out isQuit);
                    if (isQuit)
                    {
                        Utilities.PrintStatementInColor("\nReturning to the menu", ConsoleColor.DarkCyan);
                        return null;
                    }

                    // Check if the office exists
                    isExistingOfficeName = offices.Any(o => o.Location.Equals(Office, StringComparison.OrdinalIgnoreCase));
                    isExistingOfficeId = offices.Any(o => o.OfficeId.ToString() == Office);

                    if (isExistingOfficeName)
                    {
                        ChosenOffice = offices.First(o => o.Location.Equals(Office, StringComparison.OrdinalIgnoreCase));
                        isExistingOffice = true;
                    }
                    else if (isExistingOfficeId)
                    {
                        ChosenOffice = offices.First(o => o.OfficeId.ToString() == Office);
                        isExistingOffice = true;
                    }
                    else
                    {
                        Utilities.PrintStatementInColor("Office not found. Please enter a valid office.", ConsoleColor.Red);
                    }

                } while (!isExistingOffice);

                NewCompanyOffice = ChosenOffice;
            }

            // Get and validate product price
            decimal PriceInUSD = AssetToUpdate.PriceInUSD;
            decimal PriceInLocalCurrency = AssetToUpdate.PriceInLocalCurrency;
            bool isValidPrice = false;

            do
            {
                string PriceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", AssetToUpdate.PriceInUSD.ToString(), out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(PriceInUSDInput, out PriceInUSD);
                if (isValidPrice)
                {
                    PriceInLocalCurrency = Utilities.GetPriceInLocalCurrency(PriceInUSD, NewCompanyOffice.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);


            AssetToUpdate.BrandName = Utilities.FormatStringInput(NewBrandName);
            AssetToUpdate.ModelName = Utilities.FormatStringInput(NewModelName);
            AssetToUpdate.PurchaseDate = NewPurchaseDate;
            AssetToUpdate.PriceInUSD = PriceInUSD;
            AssetToUpdate.PriceInLocalCurrency = PriceInLocalCurrency;
            AssetToUpdate.OfficeId = NewCompanyOffice.OfficeId;
            AssetToUpdate.Office = NewCompanyOffice;

            return AssetToUpdate;
        }

        // Delete Company Asset
        private int HandleAssetToRemove()
        {

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            string AssetId = InputHelper.GetValidatedStringInput("Enter the Asset ID of the Company Asset you wish to delete", out bool isQuit);

            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset List", ConsoleColor.DarkCyan);
                return -1;
            }

            int parsedAssetId = int.Parse(AssetId);
            if (parsedAssetId < 0) {
                Utilities.PrintStatementInColor("\nInvalid Asset ID entered. Returning to the Company Asset List", ConsoleColor.Red);
                return -1;
            }
            else
            {
                return parsedAssetId;
            }
        }


        // Method to add an asset to an existing office
        private CompanyAsset GatherDetailsForCompanyAssetToOffice(CompanyOffice office)
        {

            // Initialize variable to hold the new asset
            CompanyAsset NewAsset = new CompanyAsset();

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            Console.WriteLine("\nWhich kind of Company Asset would you like to add?");
            Console.WriteLine("1. Laptop | 2. Mobile ");

            /* Get asset details from user */
            // Get and validate category input, accepting both number and name
            string Category = InputHelper.GetValidatedStringInput("Enter a Category (number or name)", new List<string> { "1", "Laptop", "2", "Mobile" }, out bool isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset List", ConsoleColor.DarkCyan);
                return null;
            }

            string BrandName = InputHelper.GetValidatedStringInput("Enter a Brand Name", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset List", ConsoleColor.DarkCyan);
                return null;
            }

            string ModelName = InputHelper.GetValidatedStringInput("Enter a Model Name", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset List", ConsoleColor.DarkCyan);
                return null;
            }

            // Get and validate purchase date, checking both format and if it's a future date
            DateTime PurchaseDate = InputHelper.GetValidatedDateTimeInput("Purchase Date", out isQuit);
            if (isQuit)
            {
                Utilities.PrintStatementInColor("\nReturning to the Company Asset List", ConsoleColor.DarkCyan);
                return null;
            }

            // Get and validate product price
            decimal PriceInUSD = 0;
            decimal PriceInLocalCurrency = 0;
            bool isValidPrice = false;

            do
            {
                string PriceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(PriceInUSDInput, out PriceInUSD);
                if (isValidPrice)
                {
                    PriceInLocalCurrency = Utilities.GetPriceInLocalCurrency(PriceInUSD, office.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);

            // Check for quit command
            if (isQuit) return null;

            // Create the appropriate asset based on category

            string FormattedBrandName = string.Empty;

            if (Category == "Laptop" || Category == "1")
            {
                FormattedBrandName = Utilities.FormatStringInput(BrandName);
            }
            else
            {
                FormattedBrandName = BrandName;
            }

            NewAsset = new CompanyAsset
            {
                Category = Category,
                BrandName = FormattedBrandName,
                ModelName = Utilities.FormatStringInput(ModelName),
                PurchaseDate = PurchaseDate,
                PriceInUSD = PriceInUSD,
                PriceInLocalCurrency = PriceInLocalCurrency,
                OfficeId = office.OfficeId
            };

            return NewAsset;
        }

    }
}

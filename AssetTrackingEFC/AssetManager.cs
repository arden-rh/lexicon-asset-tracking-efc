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
            var offices = _repository.GetAllOffices();
            CompanyAsset newAsset = GatherAssetDetails(offices);

            if (newAsset != null)
            {
                _repository.AddAsset(newAsset);
                Utilities.PrintStatementInColor("\nNew Company Asset added successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void AddCompanyAssetToOffice(CompanyOffice office)
        {
            CompanyAsset newAsset = GatherDetailsForCompanyAssetToOffice(office);

            if (newAsset != null)
            {
                _repository.AddAsset(newAsset);
                Utilities.PrintStatementInColor("\nNew Company Asset added successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void UpdateCompanyAsset()
        {
            var offices = _repository.GetAllOffices();
            var assets = _repository.GetAllAssets();
            CompanyAsset updatedAsset = GatherAssetDetailsToUpdate(assets, offices);

            if (updatedAsset != null)
            {
                _repository.UpdateAsset(updatedAsset);
                Utilities.PrintStatementInColor("\nCompany Asset updated successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        public void RemoveCompanyAsset()
        {
            int assetToRemoveId = HandleAssetToRemove();

            if (assetToRemoveId == -10) return;

            if (assetToRemoveId < 0)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset could not be found");
                InputHelper.PressKeyToContinue();
                return;
            }

            CompanyAsset assetToRemove = _repository.GetAssetById(assetToRemoveId);

            if (assetToRemove == null)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset could not be found");
                InputHelper.PressKeyToContinue();
                return;
            }
            else
            {
                _repository.RemoveAsset(assetToRemoveId);
                Utilities.PrintStatementInColor($"\nThe Asset with ID {assetToRemoveId} removed successfully.", ConsoleColor.Green);
                InputHelper.PressKeyToContinue();
            }
        }

        /* Gather input from user */

        // Method to add an asset to the Company Asset Table
        private CompanyAsset GatherAssetDetails(List<CompanyOffice> offices)
        {
            Console.Clear();

            // Initialize variable to hold the new asset
            CompanyAsset newAsset = new CompanyAsset();

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            Console.WriteLine("\nWhich kind of Company Asset would you like to add?");
            Console.WriteLine("1. Laptop | 2. Mobile ");

            /* Get asset details from user */
            // Get and validate category input, accepting both number and name
            string category = InputHelper.GetValidatedStringInput("Enter a Category (number or name)", new List<string> { "1", "Laptop", "2", "Mobile" }, out bool isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string brandName = InputHelper.GetValidatedStringInput("Enter a Brand Name", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string modelName = InputHelper.GetValidatedStringInput("Enter a Model Name", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Get and validate purchase date, checking both format and if it's a future date
            DateTime purchaseDate = InputHelper.GetValidatedDateTimeInput("Purchase Date", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Get and validate office
            bool isExistingOffice = false;
            CompanyOffice chosenOffice = null;

            Console.WriteLine("Available Offices:");
            foreach (var office in offices)
            {
                Utilities.PrintStatementInColor($"Office ID: {office.OfficeId} | Location: {office.Location}", ConsoleColor.Gray);
            }

            do
            {
                bool isExistingOfficeName = false;
                bool isExistingOfficeId = false;

                string office = InputHelper.GetValidatedStringInput("Enter an Office (name or id)", out isQuit);
                if (isQuit)
                {
                    ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                    InputHelper.PressKeyToContinue();
                    return null;
                }

                // Check if the office exists
                isExistingOfficeName = offices.Any(o => o.Location.Equals(office, StringComparison.OrdinalIgnoreCase));
                isExistingOfficeId = offices.Any(o => o.OfficeId.ToString() == office);

                if (isExistingOfficeName)
                {
                    chosenOffice = offices.First(o => o.Location.Equals(office, StringComparison.OrdinalIgnoreCase));
                    isExistingOffice = true;
                }
                else if (isExistingOfficeId)
                {
                    chosenOffice = offices.First(o => o.OfficeId.ToString() == office);
                    isExistingOffice = true;
                }
                else
                {
                    Utilities.PrintStatementInColor("Office not found. Please enter a valid office.", ConsoleColor.Red);
                }

            } while (!isExistingOffice);


            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("No asset was created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Get and validate product price
            decimal priceInUSD = 0;
            decimal priceInLocalCurrency = 0;
            bool isValidPrice = false;

            do
            {
                string priceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(priceInUSDInput, out priceInUSD);
                if (isValidPrice)
                {
                    priceInLocalCurrency = Utilities.GetPriceInLocalCurrency(priceInUSD, chosenOffice.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);

            // Check for quit command
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Create the appropriate asset based on category

            string formattedBrandName = string.Empty;

            if (category == "1") category = "Laptop";
            else if (category == "2") category = "Mobile";

            if (category == "Laptop")
            {
                formattedBrandName = Utilities.FormatStringInput(brandName);
            }
            else
            {
                formattedBrandName = brandName;
            }

            newAsset = new CompanyAsset
            {
                Category = category,
                BrandName = formattedBrandName,
                ModelName = Utilities.FormatStringInput(modelName),
                PurchaseDate = purchaseDate,
                PriceInUSD = priceInUSD,
                PriceInLocalCurrency = priceInLocalCurrency,
                OfficeId = chosenOffice.OfficeId
            };

            return newAsset;
        }

        // Update Company Asset
        private CompanyAsset GatherAssetDetailsToUpdate(List<CompanyAsset> assets, List<CompanyOffice> offices)
        {
            Utilities.PrintStatementInColor("Note that you cannot change the category of an asset, if it's wrong you need to delete it and create the asset from scratch.", ConsoleColor.DarkYellow);
            Utilities.PrintStatementInColor("\nYou can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            string assetId = InputHelper.GetValidatedStringInput("Enter the Asset ID of the Company Asset you wish to update", out bool isQuit);

            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not updated");
                InputHelper.PressKeyToContinue();
                return null;
            }

            int parsedAssetId = int.Parse(assetId);

            if (parsedAssetId < 0)
            {
                ConsoleUI.DisplayReturnToMenuMessage("Invalid Asset ID entered");
                InputHelper.PressKeyToContinue();

                return null;
            }
            // Find the matching Asset
            CompanyAsset assetToUpdate = assets.FirstOrDefault(a => a.Id == parsedAssetId);

            if (assetToUpdate == null)
            {
                ConsoleUI.DisplayReturnToMenuMessage("Asset not found");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Make it clear which Asset is being updated
            Utilities.PrintStatementInColor($"Updating Asset {assetToUpdate.Id}", ConsoleColor.Blue);

            // Get new details for the Asset
            Console.WriteLine("Enter new details for the Asset (Press Enter to keep Current value)");
            Utilities.PrintStatementInColor("Type 'Q' at any time to return to the main menu.", ConsoleColor.Yellow);
            Console.WriteLine("-------------------------------------------------");

            string newBrandName = InputHelper.GetValidatedStringInput("Enter a new Brand Name", assetToUpdate.BrandName, out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not updated");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string newModelName = InputHelper.GetValidatedStringInput("Enter a new Model Name", assetToUpdate.ModelName, out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not updated");
                InputHelper.PressKeyToContinue();
                return null;
            }

            DateTime newPurchaseDate = InputHelper.GetValidatedDateTimeInput("Enter a new Purchase Date", assetToUpdate.PurchaseDate, out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not updated");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string changeOfficeChoice = InputHelper.GetValidatedStringInput("Do you want to change which Company Office the Asset belongs to? Y / N", new List<string> { "Y", "N" }, out isQuit);

            CompanyOffice newCompanyOffice = assetToUpdate.Office;

            if (changeOfficeChoice == "Y")
            {
                Console.WriteLine("Available Offices:");
                foreach (var office in offices)
                {
                    Utilities.PrintStatementInColor($"Office ID: {office.OfficeId} | Location: {office.Location}", ConsoleColor.Gray);
                }

                Utilities.PrintStatementInColor($"Current Office: {assetToUpdate.OfficeId}, {assetToUpdate.Office.Location}", ConsoleColor.DarkGray);

                // Get and validate office
                bool isExistingOffice = false;
                CompanyOffice chosenOffice = null;

                do
                {
                    bool isExistingOfficeName = false;
                    bool isExistingOfficeId = false;

                    string office = InputHelper.GetValidatedStringInput("Enter a new Office (name or id)", out isQuit);
                    if (isQuit)
                    {
                        ConsoleUI.DisplayReturnToMenuMessage("The asset was not updated");
                        InputHelper.PressKeyToContinue();
                        return null;
                    }

                    // Check if the office exists
                    isExistingOfficeName = offices.Any(o => o.Location.Equals(office, StringComparison.OrdinalIgnoreCase));
                    isExistingOfficeId = offices.Any(o => o.OfficeId.ToString() == office);

                    if (isExistingOfficeName)
                    {
                        chosenOffice = offices.First(o => o.Location.Equals(office, StringComparison.OrdinalIgnoreCase));
                        isExistingOffice = true;
                    }
                    else if (isExistingOfficeId)
                    {
                        chosenOffice = offices.First(o => o.OfficeId.ToString() == office);
                        isExistingOffice = true;
                    }
                    else
                    {
                        Utilities.PrintStatementInColor("Office not found. Please enter a valid office.", ConsoleColor.Red);
                    }

                } while (!isExistingOffice);

                newCompanyOffice = chosenOffice;
            }

            // Get and validate product price
            decimal priceInUSD = assetToUpdate.PriceInUSD;
            decimal priceInLocalCurrency = assetToUpdate.PriceInLocalCurrency;
            bool isValidPrice = false;

            do
            {
                string priceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", assetToUpdate.PriceInUSD.ToString(), out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(priceInUSDInput, out priceInUSD);
                if (isValidPrice)
                {
                    priceInLocalCurrency = Utilities.GetPriceInLocalCurrency(priceInUSD, newCompanyOffice.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);


            assetToUpdate.BrandName = Utilities.FormatStringInput(newBrandName);
            assetToUpdate.ModelName = Utilities.FormatStringInput(newModelName);
            assetToUpdate.PurchaseDate = newPurchaseDate;
            assetToUpdate.PriceInUSD = priceInUSD;
            assetToUpdate.PriceInLocalCurrency = priceInLocalCurrency;
            assetToUpdate.OfficeId = newCompanyOffice.OfficeId;
            assetToUpdate.Office = newCompanyOffice;

            return assetToUpdate;
        }

        // Delete Company Asset
        private int HandleAssetToRemove()
        {

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            string assetId = InputHelper.GetValidatedStringInput("Enter the Asset ID of the Company Asset you wish to delete", out bool isQuit);

            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not removed");
                InputHelper.PressKeyToContinue();
                return -10;
            }

            int parsedAssetId = int.Parse(assetId);
            if (parsedAssetId < 0) {
                ConsoleUI.DisplayReturnToMenuMessage("Invalid Asset ID entered");
                InputHelper.PressKeyToContinue();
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
            CompanyAsset newAsset = new CompanyAsset();

            Utilities.PrintStatementInColor("You can quit at any point by entering \"Q\"", ConsoleColor.DarkYellow);
            Console.WriteLine("\nWhich kind of Company Asset would you like to add?");
            Console.WriteLine("1. Laptop | 2. Mobile ");

            /* Get asset details from user */
            // Get and validate category input, accepting both number and name
            string category = InputHelper.GetValidatedStringInput("Enter a Category (number or name)", new List<string> { "1", "Laptop", "2", "Mobile" }, out bool isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string brandName = InputHelper.GetValidatedStringInput("Enter a Brand Name", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            string modelName = InputHelper.GetValidatedStringInput("Enter a Model Name", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Get and validate purchase date, checking both format and if it's a future date
            DateTime purchaseDate = InputHelper.GetValidatedDateTimeInput("Purchase Date", out isQuit);
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Get and validate product price
            decimal priceInUSD = 0;
            decimal priceInLocalCurrency = 0;
            bool isValidPrice = false;

            do
            {
                string priceInUSDInput = InputHelper.GetValidatedStringInput("Enter a Price in USD", out isQuit);
                // Check for quit command
                if (isQuit)
                {
                    break;
                }
                // Check if input is a valid decimal
                isValidPrice = InputHelper.TryParseDecimal(priceInUSDInput, out priceInUSD);
                if (isValidPrice)
                {
                    priceInLocalCurrency = Utilities.GetPriceInLocalCurrency(priceInUSD, office.ExchangeRate);
                }
                else
                {
                    Utilities.PrintStatementInColor("Invalid price entered. Please enter a valid decimal number.", ConsoleColor.Red);
                }

            } while (!isValidPrice);

            // Check for quit command
            if (isQuit)
            {
                ConsoleUI.DisplayReturnToMenuMessage("The asset was not created");
                InputHelper.PressKeyToContinue();
                return null;
            }

            // Create the appropriate asset based on category

            string formattedBrandName = string.Empty;

            if (category == "1") category = "Laptop";
            else if (category == "2") category = "Mobile";

            if (category == "Laptop")
            {
                formattedBrandName = Utilities.FormatStringInput(brandName);
            }
            else
            {
                formattedBrandName = brandName;
            }

            newAsset = new CompanyAsset
            {
                Category = category,
                BrandName = formattedBrandName,
                ModelName = Utilities.FormatStringInput(modelName),
                PurchaseDate = purchaseDate,
                PriceInUSD = priceInUSD,
                PriceInLocalCurrency = priceInLocalCurrency,
                OfficeId = office.OfficeId
            };

            return newAsset;
        }
    }
}

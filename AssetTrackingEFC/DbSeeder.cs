/* Database Seeding */

namespace AssetTrackingEFC
{
    public static class DbSeeder
    {
        public static void Seed(MyDbContext dbContext, SpecificRates rates)
        {
            if (dbContext.CompanyOffices.Any() || dbContext.CompanyAssets.Any())
            {
                return; // DB has been seeded
            }

            // Seed Company Offices
            var Offices = GetSeededOffices(rates);

            dbContext.CompanyOffices.AddRange(Offices);
            dbContext.SaveChanges();

            // Seed Company Assets
            var Assets = GetSeededAssets(Offices);

            dbContext.CompanyAssets.AddRange(Assets);
            dbContext.SaveChanges();


        }

        public static List<CompanyOffice> GetSeededOffices(SpecificRates rates)
        {
            return new List<CompanyOffice>
            {
                new CompanyOffice("New York", "USD", 1.0m),
                new CompanyOffice("London", "GBP", rates.GBPExchangeRate),
                new CompanyOffice("Stockholm", "SEK", rates.SEKExchangeRate)
            };
        }

        public static List<CompanyAsset> GetSeededAssets(List<CompanyOffice> offices)
        {
            return new List<CompanyAsset>
            {
                new CompanyAsset
                {
                    Category = "Laptop",
                    BrandName = "Dell",
                    ModelName = "XPS 13",
                    PurchaseDate = new DateTime(2023, 5, 15),
                    PriceInUSD = 1200.00m,
                    PriceInLocalCurrency = 1200.00m * offices[0].ExchangeRate,
                    OfficeId = offices[0].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Mobile",
                    BrandName = "Apple",
                    ModelName = "iPhone 16",
                    PurchaseDate = new DateTime(2025, 6, 20),
                    PriceInUSD = 999.00m,
                    PriceInLocalCurrency = 999.00m * offices[1].ExchangeRate,
                    OfficeId = offices[1].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Laptop",
                    BrandName = "Samsung",
                    ModelName = "Galaxy Book Pro",
                    PurchaseDate = new DateTime(2024, 7, 10),
                    PriceInUSD = 799.00m,
                    PriceInLocalCurrency = 799.00m * offices[2].ExchangeRate,
                    OfficeId = offices[2].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Mobile",
                    BrandName = "Samsung",
                    ModelName = "Galaxy Tab S8",
                    PurchaseDate = new DateTime(2023, 6, 5),
                    PriceInUSD = 1100.00m,
                    PriceInLocalCurrency = 1100.00m * offices[0].ExchangeRate,
                    OfficeId = offices[0].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Laptop",
                    BrandName = "Apple",
                    ModelName = "MacBook Air",
                    PurchaseDate = new DateTime(2023, 5, 25),
                    PriceInUSD = 1359.00m,
                    PriceInLocalCurrency = 1359.00m * offices[1].ExchangeRate,
                    OfficeId = offices[1].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Mobile",
                    BrandName = "Apple",
                    ModelName = "iPhone 13 Pro",
                    PurchaseDate = new DateTime(2023, 2, 16),
                    PriceInUSD = 1299.00m,
                    PriceInLocalCurrency = 1299.00m * offices[0].ExchangeRate,
                    OfficeId= offices[0].OfficeId,
                },
                new CompanyAsset
                {
                    Category = "Laptop",
                    BrandName = "Lenovo",
                    ModelName = "ThinkPad X1 Carbon",
                    PurchaseDate = new DateTime(2023, 6, 12),
                    PriceInUSD = 1429.00m,
                    PriceInLocalCurrency = 1429.00m * offices[2].ExchangeRate,
                    OfficeId = offices[2].OfficeId,
                }
            };
        }
    }
}

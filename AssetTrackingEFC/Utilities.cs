/* Utilities */

/// <summary>
/// Class <c>Utilities</c> provides various utility functions for the application.
/// </summary>
/// 

namespace AssetTrackingEFC
{
    internal class Utilities
    {
        // Print statement in color
        public static void PrintStatementInColor(string statement, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(statement);
            Console.ResetColor();
        }

        // Write text with a specific key highlighted in color
        public static void WriteColoredKey(string text, string key, ConsoleColor color)
        {
            // Find where the key is in the text
            int index = text.IndexOf(key);

            if (index == -1)
            {
                // If the key isn't found, just write the text normally
                Console.WriteLine(text);
                return;
            }

            // Write the part before the key
            Console.Write(text.Substring(0, index));

            // Change color and write the key
            Console.ForegroundColor = color;
            Console.Write(key);

            // Reset color and write the part after the key
            Console.ResetColor();
            Console.WriteLine(text.Substring(index + key.Length));
        }

        // Format string input
        public static string FormatStringInput(string input)
        {
            input = input.ToLower();
            return char.ToUpper(input[0]) + input.Substring(1);
        }

        // Convert price from USD to local currency
        public static decimal GetPriceInLocalCurrency(decimal priceInUSD, decimal exchangeRate)
        {
            if (exchangeRate == 1.0m)
            {
                return priceInUSD;
            }
            else
            {
                decimal priceInLocalCurrency = priceInUSD * exchangeRate;
                return Math.Round(priceInLocalCurrency, 2);
            }
        }

        public static string CalculateEndOfLife(DateTime assetPurchaseDate)
        {
            DateTime endOfLifeDate = assetPurchaseDate.AddYears(3);
            DateTime now = DateTime.Now;
            TimeSpan timeUntilEndOfLife = endOfLifeDate - now;

            // Determine if EndOfLifeDate is within the next 3 or 6 months
            bool isLessThanThreeMonthsAway = endOfLifeDate <= now.AddMonths(3);
            bool isLessThanSixMonthsAway = endOfLifeDate <= now.AddMonths(6);

            if (isLessThanThreeMonthsAway)
            {
                return "Red";
            }
            else if (isLessThanSixMonthsAway)
            {
                return "Yellow";
            }
            else
            {
                return null;
            }
        }
    }
}

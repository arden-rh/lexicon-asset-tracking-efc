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
        public static void PrintStatementInColor(string Statement, ConsoleColor Color)
        {
            Console.ForegroundColor = Color;
            Console.WriteLine(Statement);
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
        public static string FormatStringInput(string Input)
        {
            Input = Input.ToLower();
            return char.ToUpper(Input[0]) + Input.Substring(1);
        }

        // Convert price from USD to local currency
        public static decimal GetPriceInLocalCurrency(decimal PriceInUSD, decimal ExchangeRate)
        {
            if (ExchangeRate == 1.0m)
            {
                return PriceInUSD;
            }
            else
            {
                decimal PriceInLocalCurrency = PriceInUSD * ExchangeRate;
                return Math.Round(PriceInLocalCurrency, 2);
            }
        }

        public static string CalculateEndOfLife(DateTime AssetPurchaseDate)
        {
            DateTime EndOfLifeDate = AssetPurchaseDate.AddYears(3);
            DateTime Now = DateTime.Now;
            TimeSpan TimeUntilEndOfLife = EndOfLifeDate - Now;

            // Determine if EndOfLifeDate is within the next 3 or 6 months
            bool IsLessThanThreeMonthsAway = EndOfLifeDate <= Now.AddMonths(3);
            bool IsLessThanSixMonthsAway = EndOfLifeDate <= Now.AddMonths(6);

            if (IsLessThanThreeMonthsAway)
            {
                return "ThreeMonths";
            }
            else if (IsLessThanSixMonthsAway)
            {
                return "SixMonths";
            }
            else
            {
                return null;
            }
        }
    }
}

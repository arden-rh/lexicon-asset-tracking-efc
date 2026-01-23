/* Input Helper */

/// <summary>
/// Class <c>InputHelper</c> provides helper methods for input validation and error handling.
/// </summary>

namespace AssetTrackingEFC
{
    public static class InputHelper
    {
        // Error handling for empty input fields method
        public static bool IsInputFieldEmpty(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Input cannot be empty. Please try again.");
                Console.ForegroundColor = ConsoleColor.White;
                return true;
            }
            return false;
        }

        public static string GetUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        // Press any key to continue method
        public static void PressKeyToContinue()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Check for quit command method
        public static bool IsQuitCommand(string input)
        {
            return input.Trim().Equals("Q", StringComparison.OrdinalIgnoreCase);
        }

        // Try parse decimal method
        public static bool TryParseDecimal(string input, out decimal result)
        {
            return Decimal.TryParse(input, out result);

        }

        /// <summary>
        /// Validation methods
        /// These methods prompt the user for input, validate it, and check for quit commands.
        /// They prompt repeatedly until valid input is received or the user chooses to quit.
        /// </summary>

        // Get validated DateTime input method
        public static DateTime GetValidatedDateTimeInput(string fieldName, out bool isQuit)
        {
            isQuit = false;
            DateTime inputDate;

            do
            {
                Console.Write($"Enter a {fieldName} (YYYY-MM-DD): ");
                string input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(input))
                {
                    isQuit = true;
                    return default;
                }
                // Error handling for empty input
                if (IsInputFieldEmpty(input)) continue;

                // Try to parse the date
                if (!DateTime.TryParse(input, out inputDate))
                {
                    Utilities.PrintStatementInColor($"Invalid {fieldName}. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }
                // Check if the date is in the future
                if (inputDate > DateTime.Now)
                {
                    Utilities.PrintStatementInColor($"{fieldName} cannot be in the future. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }

                return inputDate;

            } while (true);
        }

        public static DateTime GetValidatedDateTimeInput(string fieldName, DateTime previousDate, out bool isQuit)
        {
            isQuit = false;
            DateTime inputDate;

            do
            {
                Console.Write($"Enter a {fieldName}");
                Utilities.PrintStatementInColor($"\nCurrent Value: {previousDate.ToString("yyyy-MM-dd")}", ConsoleColor.DarkGray);
                Console.Write("New Date [YYYY-MM-DD]: ");
                string input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(input))
                {
                    isQuit = true;
                    return default;
                }
                // Accept previous input if user presses Enter
                if (string.IsNullOrWhiteSpace(input)) return previousDate;

                // Try to parse the date
                if (!DateTime.TryParse(input, out inputDate))
                {
                    Utilities.PrintStatementInColor($"Invalid {fieldName}. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }
                // Check if the date is in the future
                if (inputDate > DateTime.Now)
                {
                    Utilities.PrintStatementInColor($"{fieldName} cannot be in the future. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }

                return inputDate;

            } while (true);
        }

        // Get validated string input method
        // This method prompts the user for input, validates it, and checks for quit command,
        // returning the input or indicating if the user chose to quit.
        public static string GetValidatedStringInput(string prompt, out bool isQuit)
        {
            isQuit = false;
            string Input = string.Empty;

            do
            {
                Console.Write($"{prompt}: ");
                Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    isQuit = true;
                    return null;
                }

                // Error handling for empty input
                if (IsInputFieldEmpty(Input))
                {
                    continue;
                }

                return Input;

            } while (true);
        }

        // Get validated string input with specific valid inputs
        public static string GetValidatedStringInput(string prompt, List<string> validInputs, out bool isQuit)
        {
            isQuit = false;
            string input = string.Empty;

            do
            {
                Console.Write($"{prompt}: ");
                input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(input))
                {
                    isQuit = true;
                    return null;
                }
                // Error handling for empty input
                if (IsInputFieldEmpty(input))
                {
                    continue;
                }

                foreach (string validInput in validInputs)
                {
                    if (input.Equals(validInput, StringComparison.OrdinalIgnoreCase))
                    {
                        input = validInput; // Normalize to the valid input casing
                        return input;
                    }
                }

                // Validate against the list of valid inputs
                if (!validInputs.Contains(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid input. Please enter one of the following: {string.Join(" | ", validInputs)}");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                return input;

            } while (true);
        }
    

        public static string GetValidatedStringInput(string prompt, string previousInput, out bool isQuit)
        {
            isQuit = false;
            string input = string.Empty;

            do
            {
                Console.WriteLine($"{prompt}");
                Utilities.PrintStatementInColor($"Current Value: {previousInput}", ConsoleColor.DarkGray);
                Console.Write("New Value: ");
                input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(input))
                {
                    isQuit = true;
                    return null;
                }

                // Accept previous input if user presses Enter
                if (string.IsNullOrWhiteSpace(input)) return previousInput;

                return input;

            } while (true);
        }

    }
}




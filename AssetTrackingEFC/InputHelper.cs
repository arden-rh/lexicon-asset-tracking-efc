/* Input Helper */

/// <summary>
/// Class <c>InputHelper</c> provides helper methods for input validation and error handling.
/// </summary>

namespace AssetTrackingEFC
{
    public static class InputHelper
    {
        // Error handling for empty input fields method
        public static bool IsInputFieldEmpty(string Input)
        {
            if (string.IsNullOrWhiteSpace(Input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Input cannot be empty. Please try again.");
                Console.ForegroundColor = ConsoleColor.White;
                return true;
            }
            return false;
        }

        public static string GetUserInput(string Prompt)
        {
            Console.Write(Prompt);
            return Console.ReadLine();
        }

        // Check for quit command method
        public static bool IsQuitCommand(string Input)
        {
            return Input.Trim().Equals("Q", StringComparison.OrdinalIgnoreCase);
        }

        // Try parse decimal method
        public static bool TryParseDecimal(string Input, out decimal Result)
        {
            return Decimal.TryParse(Input, out Result);

        }

        /// <summary>
        /// Validation methods
        /// These methods prompt the user for input, validate it, and check for quit commands.
        /// They prompt repeatedly until valid input is received or the user chooses to quit.
        /// </summary>

        // Get validated DateTime input method
        public static DateTime GetValidatedDateTimeInput(string FieldName, out bool IsQuit)
        {
            IsQuit = false;
            DateTime InputDate;

            do
            {
                Console.Write($"Enter a {FieldName} (YYYY-MM-DD): ");
                string Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    IsQuit = true;
                    return default;
                }
                // Error handling for empty input
                if (IsInputFieldEmpty(Input)) continue;
                
                // Try to parse the date
                if (!DateTime.TryParse(Input, out InputDate))
                {
                    Utilities.PrintStatementInColor($"Invalid {FieldName}. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }
                // Check if the date is in the future
                if (InputDate > DateTime.Now)
                {
                    Utilities.PrintStatementInColor($"{FieldName} cannot be in the future. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }

                return InputDate;

            } while (true);
        }

        public static DateTime GetValidatedDateTimeInput(string FieldName, DateTime previousDate, out bool IsQuit)
        {
            IsQuit = false;
            DateTime InputDate;

            do
            {
                Console.Write($"Enter a {FieldName}");
                Utilities.PrintStatementInColor($"Current Value: {previousDate.ToString("yyyy-MM-dd")}", ConsoleColor.DarkGray);
                Console.Write("New Date [YYYY-MM-DD]: ");
                string Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    IsQuit = true;
                    return default;
                }
                // Accept previous input if user presses Enter
                if (string.IsNullOrWhiteSpace(Input)) return previousDate;

                // Try to parse the date
                if (!DateTime.TryParse(Input, out InputDate))
                {
                    Utilities.PrintStatementInColor($"Invalid {FieldName}. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }
                // Check if the date is in the future
                if (InputDate > DateTime.Now)
                {
                    Utilities.PrintStatementInColor($"{FieldName} cannot be in the future. Please enter a valid date.", ConsoleColor.Red);
                    continue;
                }

                return InputDate;

            } while (true);
        }

        // Get validated string input method
        // This method prompts the user for input, validates it, and checks for quit command,
        // returning the input or indicating if the user chose to quit.
        public static string GetValidatedStringInput(string Prompt, out bool IsQuit)
        {
            IsQuit = false;
            string Input = string.Empty;

            do
            {
                Console.Write($"{Prompt}: ");
                Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    IsQuit = true;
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
        public static string GetValidatedStringInput(string Prompt, List<string> ValidInputs, out bool IsQuit)
        {
            IsQuit = false;
            string Input = string.Empty;

            do
            {
                Console.Write($"{Prompt}: ");
                Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    IsQuit = true;
                    return null;
                }
                // Error handling for empty input
                if (IsInputFieldEmpty(Input))
                {
                    continue;
                }

                foreach (string validInput in ValidInputs)
                {
                    if (Input.Equals(validInput, StringComparison.OrdinalIgnoreCase))
                    {
                        Input = validInput; // Normalize to the valid input casing
                        return Input;
                    }
                }

                // Validate against the list of valid inputs
                if (!ValidInputs.Contains(Input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid input. Please enter one of the following: {string.Join(" | ", ValidInputs)}");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }
                return Input;

            } while (true);
        }
    

        public static string GetValidatedStringInput(string Prompt, string previousInput, out bool IsQuit)
        {
            IsQuit = false;
            string Input = string.Empty;

            do
            {
                Console.WriteLine($"{Prompt}");
                Utilities.PrintStatementInColor($"Current Value: {previousInput}", ConsoleColor.DarkGray);
                Console.Write("New Value: ");
                Input = Console.ReadLine().Trim();

                // Check for quit command
                if (IsQuitCommand(Input))
                {
                    IsQuit = true;
                    return null;
                }

                // Accept previous input if user presses Enter
                if (string.IsNullOrWhiteSpace(Input)) return previousInput;

                return Input;

            } while (true);
        }

    }
}




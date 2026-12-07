/*
===============================================================
Name of the Lab: Prelim Activity 01: Codac Logistics Delivery & Fuel Auditor
Developer Name : Kurt Russel B. Zarate
Subject        : IT Elective 2
Course & Block : BSIT - 3.2
Date Created   : February 18, 2026
Description    : This is a console-based application that tracks the daily fuel expenses and delivery performance of a single vehicle over a 5-day work week

The System:
- Collects Driver Profile Information
- Validates Distance Input Using While Loop
- Stores Daily Fuel Expenses in a 1D Array
- Calculates Total and Average Fuel Costs
- Determines Fuel Efficiency Rating
- Check if the Driver stayed within the Budget

C# Concepts Used:
- Data Types (String, Int, Double, Decimal, Bool)
- Loops (While, For)
- Array (1D Decimal Array)
- Conditional Statements (If / Else)
- String Interpolation ($"")
===============================================================
*/

using System.Globalization;
using CodacLogistics.Delivery_FuelAuditor.Models;
using CodacLogistics.Delivery_FuelAuditor.Services;
using CodacLogistics.Delivery_FuelAuditor.UI;

namespace CodacLogistics.Delivery_FuelAuditor
{
    class Program
    {
        // VALID INPUT RANGES
        // LIMITS KEEP THE DATA REALISTIC AND PREVENT DECIMAL OVERFLOW WHEN THE EXPENSES ARE ADDED
        const double MinDistanceKm = 1.0;
        const double MaxDistanceKm = 5000.0;
        const decimal MinBudget = 0.01m;
        const decimal MaxAmount = 1_000_000m;
        const int MaxNameLength = 60;

        static void Main(string[] args)
        {
            // SETS THE CONSOLE WINDOW TITLE
            Console.Title = "Codac Logistics - Fuel Tracking System";

            // USE ONE NUMBER FORMAT (E.G. 1,234.50) ON EVERY PC, WHATEVER ITS REGION SETTINGS ARE
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // PREPARES COLORS AND UNICODE OUTPUT
            ConsoleStyle.Initialize();

            try
            {
                RunAudit();
            }
            catch (EndOfStreamException)
            {
                // INPUT WAS CLOSED (CTRL+Z OR CTRL+D) BEFORE ALL VALUES WERE ENTERED
                Console.WriteLine();
                ConsoleStyle.WriteError("Input ended early. No report was generated.");
                Environment.ExitCode = 1;
                return;
            }

            // PAUSE BEFORE EXITING
            // ONLY WHEN SOMEONE IS TYPING: READKEY CRASHES WHEN INPUT COMES FROM A FILE OR PIPE
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine();
                ConsoleStyle.WriteHint("Press any key to exit...");
                Console.ReadKey(intercept: true);
            }
        }

        static void RunAudit()
        {
            // CREATE OBJECT INSTANCES
            DriverProfile driver = new DriverProfile();
            FuelService fuelService = new FuelService();

            ConsoleStyle.WriteBanner("CODAC LOGISTICS", "Delivery & Fuel Auditor");
            ConsoleStyle.WriteHint($"Weekly fuel and efficiency audit · {DriverProfile.WorkDays} working days");

            // ======================================================
            // TASK 1: DRIVER PROFILE INPUT AND DISTANCE VALIDATION
            // ======================================================

            ConsoleStyle.WriteSection("Step 1 of 2", "Driver profile");
            ConsoleStyle.WriteHint("Use a period for decimals, e.g. 1,250.50");

            // ASK FOR DRIVER NAME
            // STRING IS USED FOR DRIVER'S FULL NAME BECAUSE IT STORES TEXT DATA
            driver.FullName = ReadDriverName();

            // ASK FOR WEEKLY FUEL BUDGET (DECIMAL FOR MONEY)
            // DECIMAL IS USED FOR MONEY TO AVOID FLOATING-POINT ROUNDING ERRORS
            driver.WeeklyFuelBudget = ReadAmount(
                "Weekly fuel budget",
                MinBudget,
                MaxAmount,
                $"Enter a budget from {Peso(MinBudget)} to {Peso(MaxAmount)}.");

            // VALIDATE TOTAL DISTANCE USING WHILE LOOP
            // WHILE LOOP IS USED INSTEAD OF IF TO CONTINUOUSLY VALIDATE INPUT UNTIL THE USER ENTERS A VALUE BETWEEN 1.0 AND 5000.0
            while (true)
            {
                string input = ReadInput("Total distance traveled", $"{MinDistanceKm:N0} – {MaxDistanceKm:N0} km");

                // TRYPARSE RETURNS FALSE INSTEAD OF CRASHING WHEN THE INPUT IS NOT A NUMBER
                if (!InputParser.TryParseDouble(input, out double distance))
                {
                    ConsoleStyle.WriteError("Enter a number, e.g. 1,250.50");
                    continue;
                }

                // CHECK IF DISTANCE IS WITHIN VALID RANGE
                // DOUBLE IS USED FOR DISTANCE BECAUSE IT MAY CONTAIN DECIMAL VALUES
                if (distance >= MinDistanceKm && distance <= MaxDistanceKm)
                {
                    driver.TotalDistance = distance;
                    break; // EXIT LOOP IF VALID
                }

                // ERROR MESSAGE IF INVALID INPUT
                ConsoleStyle.WriteError($"Invalid distance. Enter {MinDistanceKm:N0} to {MaxDistanceKm:N0} km.");
            }

            // ======================================================
            // TASK 2: FUEL EXPENSE TRACKING USING 1D ARRAY
            // ======================================================

            ConsoleStyle.WriteSection("Step 2 of 2", "Daily fuel expenses");
            ConsoleStyle.WriteHint("Enter 0 for a day with no refueling.");

            // LOOP TO INPUT 5 DAYS OF FUEL EXPENSES
            // ARRAY IS USED TO STORE DAILY EXPENSES
            for (int i = 0; i < driver.FuelExpenses.Length; i++)
            {
                // (i + 1) IS USED BECAUSE ARRAY STARTS AT 0 BUT USERS COUNT FROM 1
                driver.FuelExpenses[i] = ReadAmount(
                    $"Day {i + 1}",
                    0m,
                    MaxAmount,
                    $"Enter an amount from {Peso(0m)} to {Peso(MaxAmount)}.");
            }

            // ======================================================
            // TASK 3: PERFORMANCE ANALYSIS
            // ======================================================

            // METHODS ARE USED TO KEEP CALCULATION LOGIC SEPARATE
            // DECIMAL IS USED FOR MONEY VALUES
            decimal totalFuelSpent = fuelService.CalculateTotalFuel(driver.FuelExpenses);
            decimal averageFuel = fuelService.CalculateAverageFuel(totalFuelSpent, driver.FuelExpenses.Length);

            // DETERMINE EFFICIENCY RATING
            // EFFICIENCY IS NULL WHEN NO FUEL WAS RECORDED (CANNOT DIVIDE BY ZERO)
            double? efficiency = fuelService.CalculateEfficiency(driver.TotalDistance, totalFuelSpent);
            EfficiencyRating efficiencyRating = fuelService.GetEfficiencyRating(efficiency);

            // CHECK IF DRIVER STAYED WITHIN BUDGET
            // BOOLEAN IS USED BECAUSE BUDGET CHECK RETURNS TRUE OR FALSE
            bool isWithinBudget = fuelService.IsWithinBudget(totalFuelSpent, driver.WeeklyFuelBudget);
            decimal budgetBalance = fuelService.CalculateBudgetBalance(totalFuelSpent, driver.WeeklyFuelBudget);
            decimal budgetUsedPercent = fuelService.CalculateBudgetUsedPercent(totalFuelSpent, driver.WeeklyFuelBudget);

            // ======================================================
            // TASK 4: DISPLAY FORMATTED AUDIT REPORT
            // ======================================================

            Console.WriteLine();
            ConsoleStyle.WriteReportHeader("AUDIT REPORT", DateTime.Now.ToString("dd MMM yyyy, h:mm tt", CultureInfo.InvariantCulture));

            // STRING INTERPOLATION ($"") IS USED FOR CLEAN AND READABLE OUTPUT
            ConsoleStyle.WriteField("Driver", driver.FullName);
            ConsoleStyle.WriteField("Total distance", $"{driver.TotalDistance:N2} km");

            ConsoleStyle.WriteHeading("Fuel expense breakdown");

            // RIGHT-ALIGN EVERY PESO AMOUNT TO THE WIDEST ONE (THE TOTAL) SO THE COLUMN LINES UP
            int amountWidth = $"{totalFuelSpent:N2}".Length;
            int barWidth = Math.Max(10, ConsoleStyle.Width - 18 - amountWidth);
            decimal highestExpense = driver.FuelExpenses.Max();

            // DISPLAY EACH DAY'S EXPENSE WITH A BAR SCALED TO THE HIGHEST DAY
            for (int i = 0; i < driver.FuelExpenses.Length; i++)
            {
                string dayLabel = $"Day {i + 1}";
                Console.Write($"  {dayLabel,-8}{Peso(driver.FuelExpenses[i], amountWidth)}  ");
                ConsoleStyle.WriteLine(ConsoleStyle.Bar(driver.FuelExpenses[i], highestExpense, barWidth), ConsoleStyle.Accent);
            }

            ConsoleStyle.WriteDivider();
            Console.WriteLine($"  {"Total",-8}{Peso(totalFuelSpent, amountWidth)}");
            Console.Write($"  {"Average",-8}{Peso(averageFuel, amountWidth)}");
            ConsoleStyle.WriteLine("  per day", ConsoleStyle.Muted);

            ConsoleStyle.WriteHeading("Efficiency");

            if (efficiency == null)
                ConsoleStyle.WriteField("Rate", "N/A (no fuel expenses recorded)");
            else
                ConsoleStyle.WriteField("Rate", $"{efficiency.Value:N2} km per PHP");

            // GREEN = HIGH, AMBER = STANDARD OR NOT RATED, RED = LOW
            StatusTone ratingTone = efficiencyRating switch
            {
                EfficiencyRating.High => StatusTone.Good,
                EfficiencyRating.Low => StatusTone.Bad,
                _ => StatusTone.Warning
            };
            ConsoleStyle.WriteStatus(fuelService.GetRatingLabel(efficiencyRating), ratingTone);

            ConsoleStyle.WriteHeading("Budget");
            ConsoleStyle.WriteField("Weekly budget", Peso(driver.WeeklyFuelBudget));
            ConsoleStyle.WriteField("Used", $"{Peso(totalFuelSpent)}  ({budgetUsedPercent:N1}%)");

            // THE BOOLEAN DECIDES WHICH BUDGET STATUS IS SHOWN
            if (isWithinBudget)
                ConsoleStyle.WriteStatus($"Within Budget · {Peso(budgetBalance)} remaining", StatusTone.Good);
            else
                ConsoleStyle.WriteStatus($"Over Budget · {Peso(-budgetBalance)} over", StatusTone.Bad);

            ConsoleStyle.WriteReportFooter();
        }

        // SHOWS A PROMPT AND READS ONE LINE OF INPUT
        static string ReadInput(string label, string? hint = null)
        {
            ConsoleStyle.WritePrompt(label, hint);
            string? input = Console.ReadLine();

            // NULL MEANS THE INPUT STREAM WAS CLOSED (CTRL+Z OR CTRL+D), SO NO MORE VALUES CAN BE READ
            if (input == null)
                throw new EndOfStreamException("Input ended before the audit was complete.");

            // INPUT FROM A FILE OR PIPE IS NOT SHOWN ON SCREEN, SO ECHO IT TO KEEP THE OUTPUT READABLE
            if (Console.IsInputRedirected)
                Console.WriteLine(input);

            return input;
        }

        // KEEPS ASKING UNTIL A NAME WITH LETTERS IS ENTERED
        static string ReadDriverName()
        {
            while (true)
            {
                // REMOVES EXTRA SPACES: "  Juan   Dela Cruz " BECOMES "Juan Dela Cruz"
                string[] words = ReadInput("Driver full name").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                string name = string.Join(' ', words);

                if (name.Length == 0)
                    ConsoleStyle.WriteError("Driver name is required.");
                else if (name.Length > MaxNameLength)
                    ConsoleStyle.WriteError($"Keep the name to {MaxNameLength} characters or fewer.");
                else if (!name.Any(char.IsLetter))
                    ConsoleStyle.WriteError("Enter a name that contains letters.");
                else
                    return name;
            }
        }

        // KEEPS ASKING UNTIL A VALID PESO AMOUNT WITHIN THE GIVEN RANGE IS ENTERED
        static decimal ReadAmount(string label, decimal minimum, decimal maximum, string rangeMessage)
        {
            while (true)
            {
                string input = ReadInput(label, "PHP");

                if (!InputParser.TryParseDecimal(input, out decimal amount))
                    ConsoleStyle.WriteError("Enter a number, e.g. 1,250.50");
                else if (amount < minimum || amount > maximum)
                    ConsoleStyle.WriteError(rangeMessage);
                else if (decimal.Round(amount, 2) != amount)
                    ConsoleStyle.WriteError("Use at most 2 decimal places, e.g. 450.75");
                else
                    return amount;
            }
        }

        // FORMATS PESOS WITH THOUSANDS SEPARATORS AND 2 DECIMALS, E.G. "PHP 1,234.50"
        // WIDTH RIGHT-ALIGNS THE NUMBER SO AMOUNTS LINE UP IN A COLUMN
        static string Peso(decimal amount, int width = 0)
        {
            return $"PHP {amount.ToString("N2", CultureInfo.InvariantCulture).PadLeft(width)}";
        }
    }
}

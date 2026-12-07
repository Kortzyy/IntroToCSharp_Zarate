using CodacLogistics.Delivery_FuelAuditor.Models;

namespace CodacLogistics.Delivery_FuelAuditor.Services
{
    public class FuelService
    {
        // EFFICIENCY THRESHOLDS (KILOMETERS TRAVELED PER PESO OF FUEL)
        public const double HighEfficiencyThreshold = 15;
        public const double StandardEfficiencyThreshold = 10;

        // CALCULATES THE TOTAL FUEL SPENT FOR ALL DAYS
        public decimal CalculateTotalFuel(decimal[] expenses)
        {
            decimal total = 0;

            // LOOP THROUGH EACH DAY'S EXPENSE
            for (int i = 0; i < expenses.Length; i++)
            {
                total += expenses[i];
            }

            return total;
        }

        // CALCULATES THE AVERAGE DAILY FUEL EXPENSE
        // DIVIDES BY THE ACTUAL NUMBER OF DAYS INSTEAD OF A HARD-CODED 5
        public decimal CalculateAverageFuel(decimal totalFuel, int numberOfDays)
        {
            if (numberOfDays <= 0)
                throw new ArgumentOutOfRangeException(nameof(numberOfDays), "Number of days must be greater than zero.");

            return totalFuel / numberOfDays;
        }

        // CALCULATES EFFICIENCY AS KILOMETERS TRAVELED PER PESO OF FUEL
        // RETURNS NULL WHEN NO FUEL WAS RECORDED, BECAUSE DIVIDING BY ZERO WOULD GIVE "INFINITY"
        // AND WRONGLY REPORT "HIGH EFFICIENCY"
        public double? CalculateEfficiency(double totalDistance, decimal totalFuel)
        {
            if (totalFuel <= 0)
                return null;

            // CONVERT DECIMAL TO DOUBLE FOR CALCULATION
            return totalDistance / (double)totalFuel;
        }

        // DETERMINES THE FUEL EFFICIENCY RATING
        public EfficiencyRating GetEfficiencyRating(double? efficiency)
        {
            // CHECK EFFICIENCY CONDITIONS
            if (efficiency == null)
                return EfficiencyRating.NotRated;
            else if (efficiency > HighEfficiencyThreshold)
                return EfficiencyRating.High;
            else if (efficiency >= StandardEfficiencyThreshold)
                return EfficiencyRating.Standard;
            else
                return EfficiencyRating.Low;
        }

        // RETURNS THE REPORT TEXT FOR EACH RATING
        public string GetRatingLabel(EfficiencyRating rating)
        {
            return rating switch
            {
                EfficiencyRating.High => "High Efficiency",
                EfficiencyRating.Standard => "Standard Efficiency",
                EfficiencyRating.Low => "Low Efficiency / Maintenance Required",
                _ => "Not Rated / No Fuel Expenses Recorded"
            };
        }

        // CHECKS IF DRIVER STAYED WITHIN BUDGET
        // SPENDING EXACTLY THE BUDGET STILL COUNTS AS WITHIN BUDGET
        public bool IsWithinBudget(decimal totalFuel, decimal budget)
        {
            return totalFuel <= budget;
        }

        // CALCULATES WHAT IS LEFT OF THE BUDGET
        // POSITIVE = AMOUNT REMAINING, NEGATIVE = AMOUNT OVER BUDGET
        public decimal CalculateBudgetBalance(decimal totalFuel, decimal budget)
        {
            return budget - totalFuel;
        }

        // CALCULATES HOW MUCH OF THE WEEKLY BUDGET WAS USED, AS A PERCENTAGE
        public decimal CalculateBudgetUsedPercent(decimal totalFuel, decimal budget)
        {
            if (budget <= 0)
                throw new ArgumentOutOfRangeException(nameof(budget), "Budget must be greater than zero.");

            return totalFuel / budget * 100;
        }
    }
}

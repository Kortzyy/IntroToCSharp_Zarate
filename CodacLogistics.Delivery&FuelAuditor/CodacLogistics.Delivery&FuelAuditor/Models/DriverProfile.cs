namespace CodacLogistics.Delivery_FuelAuditor.Models
{
    public class DriverProfile
    {
        // NUMBER OF WORKING DAYS TRACKED PER WEEK
        public const int WorkDays = 5;

        // STORES THE DRIVER'S COMPLETE NAME
        // STARTS AS AN EMPTY STRING SO IT IS NEVER NULL
        public string FullName { get; set; } = string.Empty;

        // STORES THE WEEKLY FUEL BUDGET (MONEY USES DECIMAL)
        public decimal WeeklyFuelBudget { get; set; }

        // STORES TOTAL DISTANCE TRAVELED FOR THE WEEK
        public double TotalDistance { get; set; }

        // ARRAY THAT STORES FUEL EXPENSES FOR 5 DAYS
        // READ-ONLY SO THE ARRAY CANNOT BE REPLACED WITH NULL OR AN ARRAY OF A DIFFERENT SIZE
        public decimal[] FuelExpenses { get; }

        // CONSTRUCTOR - INITIALIZES THE ARRAY SIZE TO 5 DAYS
        public DriverProfile()
        {
            FuelExpenses = new decimal[WorkDays];
        }
    }
}

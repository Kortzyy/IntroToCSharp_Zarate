namespace CodacLogistics.Delivery_FuelAuditor.Models
{
    // POSSIBLE RESULTS OF THE FUEL EFFICIENCY CHECK
    public enum EfficiencyRating
    {
        // NO FUEL WAS RECORDED, SO EFFICIENCY CANNOT BE COMPUTED (DIVISION BY ZERO)
        NotRated,

        // EFFICIENCY BELOW 10
        Low,

        // EFFICIENCY FROM 10 TO 15
        Standard,

        // EFFICIENCY ABOVE 15
        High
    }
}

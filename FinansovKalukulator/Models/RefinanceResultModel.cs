namespace FinansovKalkulator.Models
{
    public class RefinanceResultModel
    {
        public decimal OldMonthlyPayment { get; set; }
        public decimal NewMonthlyPayment { get; set; }
        public decimal OldTotalPayment { get; set; }
        public decimal NewTotalPayment { get; set; }
        public decimal Savings { get; set; }
    }
}
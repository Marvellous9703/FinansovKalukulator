using System.ComponentModel.DataAnnotations;

namespace FinansovKalkulator.Models
{
    public class LeasingInputModel
    {
        [Required(ErrorMessage = "Моля, въведете цена на актива.")]
        [Range(1, 10000000, ErrorMessage = "Цената трябва да бъде между 1 и 10000000.")]
        public decimal AssetPrice { get; set; }

        [Required(ErrorMessage = "Моля, въведете първоначална вноска.")]
        [Range(0, 10000000, ErrorMessage = "Първоначалната вноска трябва да бъде между 0 и 10000000.")]
        public decimal DownPayment { get; set; }

        [Required(ErrorMessage = "Моля, въведете срок.")]
        [Range(1, 600, ErrorMessage = "Срокът трябва да бъде между 1 и 600 месеца.")]
        public int Months { get; set; }

        [Required(ErrorMessage = "Моля, въведете годишна лихва.")]
        [Range(0, 100, ErrorMessage = "Лихвата трябва да бъде между 0 и 100.")]
        public decimal AnnualInterestRate { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace FinansovKalkulator.Models
{
    public class LoanInputModel
    {
        [Required(ErrorMessage = "Моля, въведете сума на кредита.")]
        [Range(1, 10000000, ErrorMessage = "Сумата трябва да бъде между 1 и 10000000.")]
        public decimal LoanAmount { get; set; }

        [Required(ErrorMessage = "Моля, въведете срок в месеци.")]
        [Range(1, 600, ErrorMessage = "Срокът трябва да бъде между 1 и 600 месеца.")]
        public int Months { get; set; }

        [Required(ErrorMessage = "Моля, въведете годишна лихва.")]
        [Range(0, 100, ErrorMessage = "Лихвата трябва да бъде между 0 и 100.")]
        public decimal AnnualInterestRate { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace FinansovKalkulator.Models
{
    public class RefinanceInputModel
    {
        [Required(ErrorMessage = "Моля, въведете оставаща сума.")]
        [Range(1, 10000000, ErrorMessage = "Сумата трябва да бъде между 1 и 10000000.")]
        public decimal RemainingAmount { get; set; }

        [Required(ErrorMessage = "Моля, въведете оставащ срок.")]
        [Range(1, 600, ErrorMessage = "Срокът трябва да бъде между 1 и 600 месеца.")]
        public int RemainingMonths { get; set; }

        [Required(ErrorMessage = "Моля, въведете стара лихва.")]
        [Range(0, 100, ErrorMessage = "Старата лихва трябва да бъде между 0 и 100.")]
        public decimal OldInterestRate { get; set; }

        [Required(ErrorMessage = "Моля, въведете нова лихва.")]
        [Range(0, 100, ErrorMessage = "Новата лихва трябва да бъде между 0 и 100.")]
        public decimal NewInterestRate { get; set; }

        [Required(ErrorMessage = "Моля, въведете нов срок.")]
        [Range(1, 600, ErrorMessage = "Новият срок трябва да бъде между 1 и 600 месеца.")]
        public int NewMonths { get; set; }

        [Range(0, 1000000, ErrorMessage = "Таксите трябва да бъдат между 0 и 1000000.")]
        public decimal Fees { get; set; }
    }
}
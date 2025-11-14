using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.Models
{
    public class Medicine
    {
        [Required]
        public string Name { get; set; }

        public string? Notes { get; set; }

        [Required]
        public DateOnly ExpiryDate { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must me greater than zero.")]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Required]
        public string Brand { get; set; }
    }
}

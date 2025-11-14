using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.Models
{
    public class MedinceDto
    {
        public string Name { get; set; }
        public string? Notes { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace POS.DTOs
{
    public class UpdateCartDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }
    }
}
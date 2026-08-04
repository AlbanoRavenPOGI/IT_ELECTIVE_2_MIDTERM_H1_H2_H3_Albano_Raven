using System.ComponentModel.DataAnnotations;

namespace POS.DTOs
{
    public class CheckoutFormDTO
    {
        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? CustomerEmail { get; set; }
    }
}
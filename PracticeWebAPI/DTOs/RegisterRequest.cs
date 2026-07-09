using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
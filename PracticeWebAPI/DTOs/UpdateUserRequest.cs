using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to update User details
    // ==========================================================

    public class UpdateUserRequest
    {
        // Updated Username

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50,
            ErrorMessage = "Username cannot exceed 50 characters")]
        public string Username { get; set; } = string.Empty;

        // Updated Email

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;
    }
}
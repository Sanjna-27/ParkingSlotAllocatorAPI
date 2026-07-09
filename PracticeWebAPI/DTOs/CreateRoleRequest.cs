using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to create a new Role
    // ==========================================================

    public class CreateRoleRequest
    {
        [Required(ErrorMessage = "Role Name is required")]
        [StringLength(50)]
        public string RoleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
    }
}
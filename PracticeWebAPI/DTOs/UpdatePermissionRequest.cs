using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to update Permission
    // ==========================================================

    public class UpdatePermissionRequest
    {
        [Required(ErrorMessage = "Permission Name is required")]
        [StringLength(100)]
        public string PermissionName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
    }
}
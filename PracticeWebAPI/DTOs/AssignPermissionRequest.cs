using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to assign Permission to Role
    // ==========================================================

    public class AssignPermissionRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int RoleId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int PermissionId { get; set; }
    }
}
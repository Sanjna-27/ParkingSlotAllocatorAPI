using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to assign Role to User
    // ==========================================================

    public class AssignRoleRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int RoleId { get; set; }
    }
}
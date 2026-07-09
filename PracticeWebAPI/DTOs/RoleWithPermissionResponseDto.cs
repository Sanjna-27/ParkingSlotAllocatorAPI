namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to return Roles assigned to a Permission
    // ==========================================================

    public class RoleWithPermissionResponseDto
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
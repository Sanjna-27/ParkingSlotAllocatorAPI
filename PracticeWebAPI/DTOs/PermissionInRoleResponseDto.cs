namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to return Permissions assigned to a Role
    // ==========================================================

    public class PermissionInRoleResponseDto
    {
        public int PermissionId { get; set; }

        public string PermissionName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO used to remove a Permission from a Role
    // ==========================================================

    public class RemovePermissionRequest
    {
        public int RoleId { get; set; }

        public int PermissionId { get; set; }
    }
}
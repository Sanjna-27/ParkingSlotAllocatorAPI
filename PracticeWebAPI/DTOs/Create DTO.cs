namespace ParkingSlotAllocatorAPI.DTOs
{
    // DTO used to create a new Permission
    public class CreatePermissionRequest
    {
        public string PermissionName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
namespace ParkingSlotAllocatorAPI.DTOs
{
    // DTO used to return Permission details
    public class PermissionResponseDto
    {
        public int Id { get; set; }

        public string PermissionName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
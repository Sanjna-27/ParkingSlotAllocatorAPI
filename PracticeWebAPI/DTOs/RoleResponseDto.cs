namespace ParkingSlotAllocatorAPI.DTOs
{
    public class RoleResponseDto
    {
        public int Id { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
namespace ParkingSlotAllocatorAPI.DTOs
{
    // Response DTO used to return Role details assigned to a User
    public class UserRoleResponseDto
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;
    }
}
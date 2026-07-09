namespace ParkingSlotAllocatorAPI.DTOs
{
    // Response DTO used to return Users belonging to a Role
    public class UserInRoleResponseDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
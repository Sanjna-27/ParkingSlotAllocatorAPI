namespace ParkingSlotAllocatorAPI.DTOs
{
    // DTO used to send user details back to the client
    public class UserResponseDto
    {
        // Unique Id of the user
        public int Id { get; set; }

        // Username of the user
        public string Username { get; set; } = string.Empty;

        // Email address of the user
        public string Email { get; set; } = string.Empty;
    }
}
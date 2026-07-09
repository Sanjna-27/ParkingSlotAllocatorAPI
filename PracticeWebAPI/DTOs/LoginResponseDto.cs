namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // DTO returned after successful Login
    // ==========================================================

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
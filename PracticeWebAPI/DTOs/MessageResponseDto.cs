namespace ParkingSlotAllocatorAPI.DTOs
{
    // ==========================================================
    // Generic Message Response DTO
    // Used when only a success message is returned
    // ==========================================================

    public class MessageResponseDto
    {
        public string Message { get; set; } = string.Empty;
    }
}
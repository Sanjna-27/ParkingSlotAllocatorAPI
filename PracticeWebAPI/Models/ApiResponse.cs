namespace ParkingSlotAllocatorAPI.Models
{
    // ==========================================================
    // Generic API Response
    // Used to return any type of data from API
    // ==========================================================

    public class ApiResponse<T>
    {
        // Indicates whether request is successful

        public bool Success { get; set; }

        // Response Message

        public string Message { get; set; } = string.Empty;

        // Generic Response Data

        public T? Data { get; set; }
    }
}
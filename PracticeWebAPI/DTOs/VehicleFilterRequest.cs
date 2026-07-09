namespace ParkingSlotAllocatorAPI.DTOs
{
    public class VehicleFilterRequest
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 5;

        public string? VehicleType { get; set; }

        public string? SortBy { get; set; }

        public string? SortOrder { get; set; }
    }
}
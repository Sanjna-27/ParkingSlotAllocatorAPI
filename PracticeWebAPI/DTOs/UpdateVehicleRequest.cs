using ParkingSlotAllocatorAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    public class UpdateVehicleRequest
    {
        [Required(ErrorMessage = "Vehicle Number is required")]
        [StringLength(10)]
        public string NewVehicleNumber { get; set; } = string.Empty;

        [Required]
        public VehicleType VehicleType { get; set; }
    }
}
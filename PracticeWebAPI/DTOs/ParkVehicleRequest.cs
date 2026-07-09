using ParkingSlotAllocatorAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace ParkingSlotAllocatorAPI.DTOs
{
    public class ParkVehicleRequest
    {
        


        [Required(ErrorMessage = "Vehicle Type is required")]
        [EnumDataType(typeof(VehicleType),
           ErrorMessage = "Invalid Vehicle Type")]
        public VehicleType VehicleType { get; set; }
    }
}
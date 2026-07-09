using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Services;

namespace ParkingSlotAllocatorAPI.Controllers
{
    // Marks this class as an API Controller
    [ApiController]

    // Base Route -> /Parking
    [Route("[controller]")]
    [Authorize]
    public class ParkingController : ControllerBase
    {
        // Dependency Injection
        private readonly ParkingManager _parkingManager;

        // Constructor
        public ParkingController(ParkingManager parkingManager)
        {
            _parkingManager = parkingManager;
        }

        // =====================================================
        // GET : /Parking/status
        // Returns Parking Status of all floors
        // =====================================================
        [HttpGet("status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetParkingStatus()
        {
            var result = await _parkingManager.GetParkingStatus();

            return Ok(result);
        }

        // =====================================================
        // GET : /Parking/available-slots
        // Returns available slots on every floor
        // =====================================================
        [HttpGet("available-slots")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ShowAvailableSlots()
        {
            var result = await _parkingManager.ShowAvailableSlots();

            return Ok(result);
        }

        // =====================================================
        // GET : /Parking/all
        // Returns all parked vehicles
        // Supports Pagination, Sorting and Filtering
        // JWT Authentication Required
        // =====================================================
        
        [HttpGet("all")]
        public async Task<ActionResult> GetAllVehicles(
            [FromQuery] VehicleFilterRequest request)
        {
            var vehicles = await _parkingManager.GetAllVehicles(
                request.Page,
                request.PageSize,
                request.VehicleType,
                request.SortBy,
                request.SortOrder);

            return Ok(vehicles);
        }

        // =====================================================
        // POST : /Parking
        // Parks a new vehicle
        // =====================================================
        [HttpPost]
        public async Task<ActionResult> ParkVehicle(
            [FromBody] ParkVehicleRequest request)
        {
            // Validate Request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Call Service
            var result = await _parkingManager.ParkVehicle(
                request.VehicleType);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // =====================================================
        // DELETE : /Parking/{vehicleNumber}
        // Removes vehicle from parking
        // =====================================================
        [HttpDelete("{vehicleNumber}")]
        public async Task<ActionResult> RemoveVehicle(string vehicleNumber)
        {
            if (string.IsNullOrWhiteSpace(vehicleNumber))
            {
                return BadRequest(new
                {
                    Message = "Vehicle Number Required"
                });
            }

            var result = await _parkingManager.RemoveVehicle(vehicleNumber);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        // =====================================================
        // PUT : /Parking/{vehicleNumber}
        // Updates Vehicle Number and Vehicle Type
        // =====================================================
        [HttpPut("{vehicleNumber}")]
        public async Task<ActionResult> UpdateVehicle(
            string vehicleNumber,
            [FromBody] UpdateVehicleRequest request)
        {
            // Validate Request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _parkingManager.UpdateVehicle(
                vehicleNumber,
                request.NewVehicleNumber,
                request.VehicleType);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        // =====================================================
        // GET : /Parking/search?search=T1001
        // Search Vehicle by Vehicle Number
        // =====================================================
        [HttpGet("search")]
        public async Task<ActionResult> SearchVehicles(string search)
        {
            var result = await _parkingManager.SearchVehicles(search);

            return Ok(result);
        }
    }
}
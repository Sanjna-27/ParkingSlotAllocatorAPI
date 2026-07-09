using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParkingSlotAllocatorAPI.DTOs;


namespace ParkingSlotAllocatorAPI.Services
{
    public class ParkingManager
    {

        private readonly ApplicationDbContext _context;

        private readonly IMapper _mapper;

        private readonly ILogger<ParkingManager> _logger;

        public ParkingManager(ApplicationDbContext context, IMapper mapper, ILogger<ParkingManager> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }


        

        //Get the vehical size based on the type
        public double GetVehicleSize(VehicleType type)
        {
            if (type == VehicleType.Truck)
                return 2;

            if (type == VehicleType.Car)
                return 1;

            return 0.5;
        }


        

        // ==========================================================
        // Generate Vehicle Number
        // Generates Vehicle Number based on Vehicle Type
        // ==========================================================

        private async Task<string> GenerateVehicleNumber(
            VehicleType type)
        {
            string prefix = type switch
            {
                VehicleType.Car => "C",
                VehicleType.Bike => "B",
                VehicleType.Truck => "T",
                _ => "V"
            };

            string? lastVehicleNumber =
                await _context.Vehicles
                    .Where(v => v.Type == type)
                    .OrderByDescending(v => v.Id)
                    .Select(v => v.VehicleNumber)
                    .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastVehicleNumber))
            {
                return $"{prefix}1001";
            }

            string numericPart =
    new string(lastVehicleNumber
        .Skip(1)
        .TakeWhile(char.IsDigit)
        .ToArray());

            int number = int.Parse(numericPart);

            number++;

            return $"{prefix}{number}";
        }

        // ==========================================================
        // Park Vehicle
        // Generates Vehicle Number Automatically
        // Allocates Parking Slot
        // Saves Vehicle into Database
        // ==========================================================

        public async Task<ApiResponse<VehicleResponseDto>> ParkVehicle(VehicleType type)
        {
            // Generate Vehicle Number
            string vehicleNumber = await GenerateVehicleNumber(type);

            _logger.LogInformation(
                "Parking request received for vehicle {VehicleNumber}",
                vehicleNumber);

            // Decide Floor based on Vehicle Type
            string floorName = type switch
            {
                VehicleType.Truck => "Ground Floor",
                VehicleType.Car => "Middle Floor",
                VehicleType.Bike => "Top Floor",
                _ => throw new Exception("Invalid Vehicle Type")
            };

            // Calculate Required Space
            double requiredSpace = GetVehicleSize(type);

            // Total Slots for every floor
            double totalSlots = 10;

            // Calculate Used Slots from Database
            double usedSlots = type switch
            {
                VehicleType.Truck => await _context.Vehicles.CountAsync(v => v.Type == VehicleType.Truck) * 2,

                VehicleType.Car => await _context.Vehicles.CountAsync(v => v.Type == VehicleType.Car),

                VehicleType.Bike => await _context.Vehicles.CountAsync(v => v.Type == VehicleType.Bike) * 0.5,

                _ => 0
            };

            // Calculate Available Slots
            double availableSlots = totalSlots - usedSlots;

            // Check Parking Availability
            if (availableSlots < requiredSpace)
            {
                _logger.LogWarning(
                    "No slots available for vehicle {VehicleNumber}",
                    vehicleNumber);

                return new ApiResponse<VehicleResponseDto>
                {
                    Success = false,
                    Message = "No Available Parking Space."
                };
            }

            // Create Vehicle
            Vehicle vehicle = new Vehicle(vehicleNumber, type);

            // Save Floor Name
            vehicle.FloorName = floorName;

            // Save into Database
            _context.Vehicles.Add(vehicle);

            await _context.SaveChangesAsync();

            // Map Entity to DTO
            VehicleResponseDto dto = _mapper.Map<VehicleResponseDto>(vehicle);

            _logger.LogInformation(
                "Vehicle {VehicleNumber} parked successfully",
                vehicleNumber);

            return new ApiResponse<VehicleResponseDto>
            {
                Success = true,
                Message = "Vehicle Parked Successfully",
                Data = dto
            };
        }


        //remove vehical method
        public async Task<ApiResponse<MessageResponseDto>> RemoveVehicle(string vehicleNumber)
        {
            if (string.IsNullOrWhiteSpace(vehicleNumber))
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Vehicle Number Required"
                };
            }

            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v =>
                    v.VehicleNumber.ToLower() == vehicleNumber.ToLower());

            if (vehicle == null)
            {
                return new ApiResponse<MessageResponseDto>
                {
                    Success = false,
                    Message = "Vehicle Not Found"
                };
            }

            _logger.LogInformation(
                "Removing vehicle {VehicleNumber}",
                vehicle.VehicleNumber);

            _context.Vehicles.Remove(vehicle);

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Vehicle {VehicleNumber} removed successfully",
                vehicle.VehicleNumber);

            return new ApiResponse<MessageResponseDto>
            {
                Success = true,
                Message = "Vehicle Removed Successfully",
                Data = new MessageResponseDto
                {
                    Message = "Vehicle Removed Successfully"
                }
            };
        }





        //Update
        public async Task<ApiResponse<VehicleResponseDto>> UpdateVehicle(
            string vehicleNumber,
            string newVehicleNumber,
            VehicleType vehicleType)
        {
            var vehicle = _context.Vehicles
                .FirstOrDefault(v =>
                    v.VehicleNumber.ToLower() ==
                    vehicleNumber.ToLower());

            if (vehicle == null)
            {
                return new ApiResponse<VehicleResponseDto>
                {
                    Success = false,
                    Message = "Vehicle Not Found"
                };
            }

            vehicle.VehicleNumber = newVehicleNumber;
            vehicle.Type = vehicleType;

            await _context.SaveChangesAsync();

            return new ApiResponse<VehicleResponseDto>
            {
                Success = true,
                Message = "Vehicle Updated Successfully",
                Data = new VehicleResponseDto
                {
                    VehicleNumber = vehicle.VehicleNumber,
                    VehicleType = vehicle.Type.ToString(),
                    EntryTime = vehicle.EntryTime
                        .ToString("dd/MM/yyyy hh:mm tt")
                }
            };
        }




        //getparking status
        public async Task<object> GetParkingStatus()
        {
            var vehicles = await _context.Vehicles
                .AsNoTracking()
                .ToListAsync();

            var groundVehicles = vehicles
                .Where(v => v.Type == VehicleType.Truck)
                .ToList();

            var middleVehicles = vehicles
                .Where(v => v.Type == VehicleType.Car)
                .ToList();

            var topVehicles = vehicles
                .Where(v => v.Type == VehicleType.Bike)
                .ToList();

            return new
            {
                GroundFloor = new
                {
                    FloorName = "Ground Floor",
                    TotalSlots = 10,
                    UsedSlots = groundVehicles.Count * 2,
                    Vehicles = groundVehicles
                },

                MiddleFloor = new
                {
                    FloorName = "Middle Floor",
                    TotalSlots = 10,
                    UsedSlots = middleVehicles.Count,
                    Vehicles = middleVehicles
                },

                TopFloor = new
                {
                    FloorName = "Top Floor",
                    TotalSlots = 10,
                    UsedSlots = topVehicles.Count * 0.5,
                    Vehicles = topVehicles
                }
            };
        }
        //get all vehicles
        public async Task<PagedResponse<Vehicle>> GetAllVehicles(int page, int pageSize, string? vehicleType, string? sortBy, string? sortOrder)


        {
            if (page <= 0)
            {
                page = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            if (pageSize > 100)
            {
                pageSize = 100;
            }

            var query =
                _context.Vehicles
                    .AsNoTracking()
                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(vehicleType))
            {
                if (!Enum.TryParse<VehicleType>(
                        vehicleType,
                        true,
                        out var parsedType))
                {
                    throw new ArgumentException(
                        "Invalid Vehicle Type");
                }

                query = query.Where(
                    v => v.Type == parsedType);
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                sortOrder = sortOrder?.ToLower() ?? "asc";

                switch (sortBy.ToLower())
                {
                    case "vehiclenumber":

                        query = sortOrder == "desc"
                            ? query.OrderByDescending(
                                v => v.VehicleNumber)
                            : query.OrderBy(
                                v => v.VehicleNumber);

                        break;

                    case "entrytime":

                        query = sortOrder == "desc"
                            ? query.OrderByDescending(
                                v => v.EntryTime)
                            : query.OrderBy(
                                v => v.EntryTime);

                        break;

                    default:

                        throw new ArgumentException(
                            "Invalid SortBy value");
                }
            }

            var totalRecords =
                await query.CountAsync();

            var vehicles =
                await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return new PagedResponse<Vehicle>
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages =
                    (int)Math.Ceiling(
                        totalRecords /
                        (double)pageSize),

                Data = vehicles
            };
        }

        //show available slots

        public async Task<object> ShowAvailableSlots()
        {
            var vehicles = await _context.Vehicles
                .AsNoTracking()
                .ToListAsync();

            double groundUsed = vehicles.Count(v => v.Type == VehicleType.Truck) * 2;

            double middleUsed = vehicles.Count(v => v.Type == VehicleType.Car);

            double topUsed = vehicles.Count(v => v.Type == VehicleType.Bike) * 0.5;

            return new
            {
                GroundFloorAvailable = 10 - groundUsed,
                MiddleFloorAvailable = 10 - middleUsed,
                TopFloorAvailable = 10 - topUsed
            };
        }

        public async Task<List<Vehicle>>
    SearchVehicles(string search)
        {
            return await _context.Vehicles
                .AsNoTracking()
                .Where(v =>
                    v.VehicleNumber.Contains(search))
                .ToListAsync();
        }
    }
}
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using ParkingSlotAllocatorAPI.Data;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;
using ParkingSlotAllocatorAPI.Services;
using Xunit;
using FluentAssertions;

namespace ParkingSlotAllocatorAPI.Tests
{
    public class ParkingManagerTests
    {
        private readonly ParkingManager _parkingManager;

        private readonly ApplicationDbContext _context;

        private readonly Mock<ILogger<ParkingManager>> _loggerMock;

        private readonly Mock<IMapper> _mapperMock;


        public ParkingManagerTests()
        {
            _loggerMock = new Mock<ILogger<ParkingManager>>();

            _mapperMock = new Mock<IMapper>();

        _mapperMock.Setup(m => m.Map<VehicleResponseDto>(It.IsAny<Vehicle>())).Returns((Vehicle vehicle) => new VehicleResponseDto

            {
               VehicleNumber = vehicle.VehicleNumber,
               VehicleType = vehicle.Type.ToString(),
               EntryTime = vehicle.EntryTime.ToString("dd/MM/yyyy hh:mm tt")
            });

            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _parkingManager = new ParkingManager(_context, _mapperMock.Object, _loggerMock.Object);


        _mapperMock.Setup(m => m.Map<MessageResponseDto>(It.IsAny<Vehicle>())).Returns((Vehicle vehicle) => new MessageResponseDto
         {
            Message = "Vehicle Removed Successfully"
        });

        }



        #region Helper Methods

        private async Task<Vehicle> AddVehicleAsync(
            string vehicleNumber,
            VehicleType type)
        {
            var vehicle = new Vehicle(vehicleNumber, type)
            {
                FloorName = type switch
                {
                    VehicleType.Car => "Middle Floor",
                    VehicleType.Bike => "Top Floor",
                    VehicleType.Truck => "Ground Floor",
                    _ => ""
                }
            };

            _context.Vehicles.Add(vehicle);

            await _context.SaveChangesAsync();

            return vehicle;
        }

        private async Task AddMultipleVehiclesAsync(
            int count,
            VehicleType type)
        {
            for (int i = 1; i <= count; i++)
            {
                string prefix = type switch
                {
                    VehicleType.Car => "C",
                    VehicleType.Bike => "B",
                    VehicleType.Truck => "T",
                    _ => "V"
                };

                await AddVehicleAsync(
                    $"{prefix}{i}",
                    type);
            }
        }

        private async Task<int> GetVehicleCountAsync()
        {
            return await _context.Vehicles.CountAsync();
        }

        private async Task<Vehicle?> GetVehicleAsync(
            string vehicleNumber)
        {
            return await _context.Vehicles.FirstOrDefaultAsync(
                v => v.VehicleNumber == vehicleNumber);
        }

        private async Task<bool> VehicleExistsAsync(
            string vehicleNumber)
        {
            return await _context.Vehicles.AnyAsync(
                v => v.VehicleNumber == vehicleNumber);
        }

        #endregion

        //Test cases for parkvehicle method
        [Fact]
        public async Task ParkVehicle_Should_Return_Success_When_Car_Slot_Is_Available()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result);

            Assert.True(result.Success);

            Assert.Equal("Vehicle Parked Successfully", result.Message);



            Assert.NotNull(result.Data);

            Assert.Equal(
                "Car",
                result.Data.VehicleType);

            Assert.False(
                string.IsNullOrWhiteSpace(
                    result.Data.VehicleNumber));

            Assert.Single(_context.Vehicles);
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Success_When_Bike_Slot_Is_Available()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Bike;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result);

            Assert.True(result.Success);

            Assert.Equal(
                "Vehicle Parked Successfully",
                result.Message);

            Assert.NotNull(result.Data);

            Assert.Equal(
                "Bike",
                result.Data.VehicleType);

            Assert.False(
                string.IsNullOrWhiteSpace(
                    result.Data.VehicleNumber));

            Assert.Single(_context.Vehicles);
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Success_When_Truck_Slot_Is_Available()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Truck;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result);

            Assert.True(result.Success);

            Assert.Equal("Vehicle Parked Successfully", result.Message);



            Assert.NotNull(result.Data);

            Assert.Equal("Truck", result.Data.VehicleType);



            Assert.False(string.IsNullOrWhiteSpace(result.Data.VehicleNumber));



            Assert.Single(_context.Vehicles);
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Failure_When_Car_Slots_Are_Full()
        {
            // Arrange
            for (int i = 1; i <= 10; i++)
            {
                _context.Vehicles.Add(new Vehicle($"C{i}", VehicleType.Car)
                {
                    FloorName = "Middle Floor"
                });
            }

            await _context.SaveChangesAsync();

            // Act
            var result = await _parkingManager.ParkVehicle(VehicleType.Car);

            // Assert
            Assert.NotNull(result);

            Assert.False(result.Success);

            Assert.Equal(
                "No Available Parking Space.",
                result.Message);

            // Verify no new vehicle was added
            Assert.Equal(10, _context.Vehicles.Count());

            // Verify only Car records exist
            Assert.All(
                _context.Vehicles,
                vehicle => Assert.Equal(VehicleType.Car, vehicle.Type));
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Failure_When_Bike_Slots_Are_Full()
        {
            // Arrange
            for (int i = 1; i <= 20; i++)
            {
                _context.Vehicles.Add(new Vehicle($"B{i}", VehicleType.Bike)
                {
                    FloorName = "Top Floor"
                });
            }

            await _context.SaveChangesAsync();

            // Act
            var result = await _parkingManager.ParkVehicle(VehicleType.Bike);

            // Assert
            Assert.NotNull(result);

            Assert.False(result.Success);

            Assert.Equal(
                "No Available Parking Space.",
                result.Message);

            // Verify no new bike was added
            Assert.Equal(20, _context.Vehicles.Count());

            // Verify all vehicles are bikes
            Assert.All(
                _context.Vehicles,
                vehicle => Assert.Equal(VehicleType.Bike, vehicle.Type));
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Failure_When_Truck_Slots_Are_Full()
        {
            // Arrange
            for (int i = 1; i <= 5; i++)
            {
                _context.Vehicles.Add(new Vehicle($"T{i}", VehicleType.Truck)
                {
                    FloorName = "Ground Floor"
                });
            }

            await _context.SaveChangesAsync();

            // Act
            var result = await _parkingManager.ParkVehicle(VehicleType.Truck);

            // Assert
            Assert.NotNull(result);

            Assert.False(result.Success);

            Assert.Equal(
                "No Available Parking Space.",
                result.Message);

            // Verify no new truck was added
            Assert.Equal(5, _context.Vehicles.Count());

            // Verify all vehicles are trucks
            Assert.All(
                _context.Vehicles,
                vehicle => Assert.Equal(VehicleType.Truck, vehicle.Type));
        }

        [Fact]
        public async Task ParkVehicle_Should_Throw_Exception_When_Invalid_VehicleType_Is_Passed()
        {
            // Arrange
            VehicleType vehicleType = (VehicleType)100;

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _parkingManager.ParkVehicle(vehicleType);
            });
        }

        [Fact]
        public async Task ParkVehicle_Should_Generate_Vehicle_Number()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result.Data);

            Assert.False(
                string.IsNullOrWhiteSpace(
                    result.Data.VehicleNumber));
        }

        [Fact]
        public async Task ParkVehicle_Should_Save_Vehicle_In_Database()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.Single(_context.Vehicles);

            var vehicle = _context.Vehicles.First();

            Assert.Equal(
                VehicleType.Car,
                vehicle.Type);
        }

        [Fact]
        public async Task ParkVehicle_Should_Assign_Correct_Floor_For_Car()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            var vehicle = _context.Vehicles.First();

            Assert.Equal(
                "Middle Floor",
                vehicle.FloorName);
        }

        [Fact]
        public async Task ParkVehicle_Should_Assign_Correct_Floor_For_Bike()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Bike;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            var vehicle = _context.Vehicles.First();

            Assert.Equal(
                "Top Floor",
                vehicle.FloorName);
        }


        [Fact]
        public async Task ParkVehicle_Should_Assign_Correct_Floor_For_Truck()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Truck;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            var vehicle = _context.Vehicles.First();

            Assert.Equal(
                "Ground Floor",
                vehicle.FloorName);
        }

        [Fact]
        public async Task ParkVehicle_Should_Save_EntryTime()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result.Data);

            Assert.False(
                string.IsNullOrWhiteSpace(
                    result.Data.EntryTime));
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Correct_Success_Message()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.Equal(
                "Vehicle Parked Successfully",
                result.Message);
        }

        [Fact]
        public async Task ParkVehicle_Should_Return_Correct_VehicleType()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Bike;

            // Act
            var result = await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.NotNull(result.Data);

            Assert.Equal(
                "Bike",
                result.Data.VehicleType);
        }

        [Fact]
        public async Task ParkVehicle_Should_Create_Only_One_Record()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            Assert.Single(_context.Vehicles);
        }

        [Fact]
        public async Task ParkVehicle_Should_Log_Information_When_Parking_Succeeds()
        {
            // Arrange
            VehicleType vehicleType = VehicleType.Car;

            // Act
            await _parkingManager.ParkVehicle(vehicleType);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.AtLeastOnce);
        }

        [Fact]
        public async Task ParkVehicle_Should_Log_Warning_When_Parking_Is_Full()
        {
            // Arrange
            for (int i = 1; i <= 10; i++)
            {
                _context.Vehicles.Add(new Vehicle($"C{i}", VehicleType.Car)
                {
                    FloorName = "Middle Floor"
                });
            }

            await _context.SaveChangesAsync();

            // Act
            await _parkingManager.ParkVehicle(VehicleType.Car);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.AtLeastOnce);

        }


        //Testcases for RemoveVehicle method
        #region RemoveVehicle Tests

        [Fact]
        public async Task RemoveVehicle_Should_Remove_Car_Successfully()
        {
            // Arrange
            await AddVehicleAsync("C101", VehicleType.Car);

            // Act
            var result = await _parkingManager.RemoveVehicle("C101");

            // Assert
            result.Success.Should().BeTrue();

            result.Message.Should()
                  .Be("Vehicle Removed Successfully");

            result.Data.Should().NotBeNull();

            (await GetVehicleCountAsync())
                .Should()
                .Be(0);
        }


        [Fact]
        public async Task RemoveVehicle_Should_Remove_Bike_Successfully()
        {
            // Arrange
            await AddVehicleAsync("B101", VehicleType.Bike);
            // Act
            var result = await _parkingManager.RemoveVehicle("B101");
            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Vehicle Removed Successfully");
            result.Data.Should().NotBeNull();
            (await GetVehicleCountAsync())
                .Should()
                .Be(0);
        }


        [Fact]
        public async Task RemoveVehicle_Should_Remove_Truck_Successfully()
        {
            // Arrange
            await AddVehicleAsync("T101", VehicleType.Truck);

            // Act
            var result = await _parkingManager.RemoveVehicle("T101");

            // Assert
            result.Success.Should().BeTrue();

            result.Message.Should().Be("Vehicle Removed Successfully");

            result.Data.Should().NotBeNull();

            (await GetVehicleCountAsync())
                .Should()
                .Be(0);
        }


        [Fact]
        public async Task RemoveVehicle_Should_Remove_Record_From_Database()
        {
            // Arrange
            await AddVehicleAsync("C101", VehicleType.Car);

            // Act
            await _parkingManager.RemoveVehicle("C101");

            // Assert
            var vehicle = await GetVehicleAsync("C101");

            vehicle.Should().BeNull();
        }


        [Fact]
        public async Task RemoveVehicle_Should_Return_Success_Message()
        {
            // Arrange
            await AddVehicleAsync("C101", VehicleType.Car);

            // Act
            var result = await _parkingManager.RemoveVehicle("C101");

            // Assert
            result.Message.Should().Be("Vehicle Removed Successfully");
        }


        [Fact]
        public async Task RemoveVehicle_Should_Return_Success_Response()
        {
            // Arrange
            await AddVehicleAsync("C101", VehicleType.Car);

            // Act
            var result = await _parkingManager.RemoveVehicle("C101");

            // Assert
            result.Success.Should().BeTrue();
        }


        [Fact]
        public async Task RemoveVehicle_Should_Return_MessageResponseDto()
        {
            // Arrange
            await AddVehicleAsync("C101", VehicleType.Car);

            // Act
            var result = await _parkingManager.RemoveVehicle("C101");

            // Assert
            result.Data.Should().NotBeNull();

            result.Data.Message.Should()
                  .Be("Vehicle Removed Successfully");
        }


        #endregion

    }
}
using AutoMapper;
using ParkingSlotAllocatorAPI.DTOs;
using ParkingSlotAllocatorAPI.Models;

namespace ParkingSlotAllocatorAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Vehicle, VehicleResponseDto>()
                .ForMember(
                    dest => dest.VehicleType,
                    opt => opt.MapFrom(
                        src => src.Type.ToString()))
                .ForMember(
                    dest => dest.EntryTime,
                    opt => opt.MapFrom(
                        src => src.EntryTime.ToString("dd/MM/yyyy hh:mm tt")));
        }
    }
}
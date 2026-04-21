using AutoMapper;
using HotelBooking.Domain.Entities;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.Role, opt => opt.MapFrom(s => s.Role.Name));
            
        // Hotel
        CreateMap<Hotel, HotelListDto>()
            .ForMember(d => d.IsFullyBooked, opt => opt.Ignore()) // Computed later
            .ForMember(d => d.StartingPrice, opt => opt.Ignore()); // Computed later
            
        CreateMap<Hotel, HotelDetailDto>()
            .IncludeBase<Hotel, HotelListDto>();
            
        CreateMap<CreateHotelDto, Hotel>();
        
        // Rooms & Categories
        CreateMap<RoomCategory, RoomCategoryDto>();
        CreateMap<Room, RoomDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
            
        CreateMap<Room, AvailableRoomDto>()
            .IncludeBase<Room, RoomDto>()
            .ForMember(d => d.FinalPricePerNight, opt => opt.Ignore())
            .ForMember(d => d.IsAvailable, opt => opt.Ignore());
            
        // Amenities
        CreateMap<Amenity, AmenityDto>();
        
        CreateMap<HotelAmenity, AmenityDto>()
            .ConstructUsing((ha, ctx) => ctx.Mapper.Map<AmenityDto>(ha.Amenity));
            
        CreateMap<RoomAmenity, AmenityDto>()
            .ConstructUsing((ra, ctx) => ctx.Mapper.Map<AmenityDto>(ra.Amenity));
            
        // Booking
        CreateMap<Booking, BookingDetailDto>()
            .ForMember(d => d.HotelName, opt => opt.MapFrom(s => s.Hotel.Name))
            .ForMember(d => d.RoomName, opt => opt.MapFrom(s => $"{s.Room.RoomCategory.Name} - {s.Room.RoomNumber}"))
            .ForMember(d => d.BookingStatus, opt => opt.MapFrom(s => s.BookingStatus));
    }
}

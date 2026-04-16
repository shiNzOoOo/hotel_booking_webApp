using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Interfaces.Services;

public interface IHotelService
{
    Task<IEnumerable<HotelListDto>> GetAllHotelsAsync();
    Task<HotelDetailDto?> GetHotelByIdAsync(int id);
    Task<HotelDetailDto> CreateHotelAsync(CreateHotelDto dto);
    Task<IEnumerable<RoomCategoryDto>> GetRoomCategoriesAsync(int hotelId);
    Task<IEnumerable<RoomDto>> GetRoomsAsync(int hotelId);
    Task<IEnumerable<AvailableRoomDto>> GetAvailableRoomsAsync(int hotelId, System.DateTime checkIn, System.DateTime checkOut);
    Task<IEnumerable<AmenityDto>> GetHotelAmenitiesAsync(int hotelId);
}

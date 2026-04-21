using System.Threading.Tasks;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Interfaces.Services;

public interface IBookingService
{
    Task<BookingDetailDto> CreateBookingAsync(CreateBookingDto dto, int userId);
    Task<BookingDetailDto?> GetBookingAsync(int id, int userId);
    Task CancelBookingAsync(int id, int userId);
}

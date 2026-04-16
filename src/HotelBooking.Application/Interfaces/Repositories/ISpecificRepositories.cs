using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces.Repositories;

public interface IHotelRepository : IRepository<Hotel>
{
    Task<Hotel?> GetHotelWithDetailsAsync(int id);
}

public interface IRoomRepository : IRepository<Room>
{
    Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId);
}

public interface IBookingRepository : IRepository<Booking>
{
    Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId);
    Task<bool> HasOverlappingBookingsAsync(int roomId, System.DateTime checkIn, System.DateTime checkOut);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

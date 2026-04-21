using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Infrastructure.Data;

namespace HotelBooking.Infrastructure.Repositories;

public class HotelRepository : Repository<Hotel>, IHotelRepository
{
    public HotelRepository(HotelBookingDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Hotel>> GetAllAsync()
    {
        return await _context.Hotels
            .Include(h => h.RoomCategories)
            .Include(h => h.Rooms).ThenInclude(r => r.RoomCategory)
            .Include(h => h.HotelAmenities).ThenInclude(ha => ha.Amenity)
            .ToListAsync();
    }

    public async Task<Hotel?> GetHotelWithDetailsAsync(int id)
    {
        return await _context.Hotels
            .Include(h => h.RoomCategories)
            .Include(h => h.Rooms)
            .Include(h => h.HotelAmenities)
            .ThenInclude(ha => ha.Amenity)
            .FirstOrDefaultAsync(h => h.Id == id);
    }
}

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(HotelBookingDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId)
    {
        return await _context.Rooms
            .Include(r => r.RoomCategory)
            .Where(r => r.HotelId == hotelId)
            .ToListAsync();
    }
}

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(HotelBookingDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
    {
        return await _context.Bookings
            .Include(b => b.Hotel)
            .Include(b => b.Room)
            .ThenInclude(r => r.RoomCategory)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasOverlappingBookingsAsync(int roomId, DateTime checkIn, DateTime checkOut)
    {
        // Active bookings that overlap with requested dates
        // Booking is active if it's Pending or Confirmed
        return await _context.Bookings
            .AnyAsync(b => b.RoomId == roomId 
                && (b.BookingStatus == "Pending" || b.BookingStatus == "Confirmed")
                && b.CheckInDate < checkOut
                && b.CheckOutDate > checkIn);
    }
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(HotelBookingDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}

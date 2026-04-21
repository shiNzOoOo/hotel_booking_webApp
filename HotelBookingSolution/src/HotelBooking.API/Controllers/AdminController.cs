using System;
using System.Linq;
using System.Threading.Tasks;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Roles = "Admin")] // Uncomment when role-based auth is fully wired
public class AdminController : ControllerBase
{
    private readonly HotelBookingDbContext _context;
    private readonly IHotelService _hotelService;

    public AdminController(HotelBookingDbContext context, IHotelService hotelService)
    {
        _context = context;
        _hotelService = hotelService;
    }

    // ─── Dashboard Stats ─────────────────────────────────────────────────────
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalBookings   = await _context.Bookings.CountAsync();
        var activeHotels    = await _context.Hotels.CountAsync(h => h.IsActive);
        var totalUsers      = await _context.Users.CountAsync();
        var revenue         = await _context.Bookings
                                .Where(b => b.FinalAmount != null)
                                .SumAsync(b => b.FinalAmount!.Value);

        var confirmedCount  = await _context.Bookings.CountAsync(b => b.BookingStatus == "Confirmed");
        var pendingCount    = await _context.Bookings.CountAsync(b => b.BookingStatus == "Pending");
        var cancelledCount  = await _context.Bookings.CountAsync(b => b.BookingStatus == "Cancelled");
        var completedCount  = await _context.Bookings.CountAsync(b => b.BookingStatus == "Completed");

        // Month-over-month: bookings in current vs prev month
        var now         = DateTime.UtcNow;
        var thisMonth   = await _context.Bookings.CountAsync(b => b.CreatedAt.Month == now.Month && b.CreatedAt.Year == now.Year);
        var lastMonth   = await _context.Bookings.CountAsync(b => b.CreatedAt.Month == now.AddMonths(-1).Month && b.CreatedAt.Year == now.AddMonths(-1).Year);

        double growthPct = lastMonth == 0 ? 100 : Math.Round((double)(thisMonth - lastMonth) / lastMonth * 100, 1);

        return Ok(new
        {
            totalBookings,
            activeHotels,
            totalUsers,
            totalRevenue = revenue,
            bookingsByStatus = new { confirmed = confirmedCount, pending = pendingCount, cancelled = cancelledCount, completed = completedCount },
            monthlyGrowth = growthPct
        });
    }

    // ─── All Bookings ─────────────────────────────────────────────────────────
    [HttpGet("bookings")]
    public async Task<IActionResult> GetAllBookings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null)
    {
        var query = _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Hotel)
            .Include(b => b.Room).ThenInclude(r => r.RoomCategory)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(b => b.BookingStatus == status);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(b =>
                (b.BookingReference != null && b.BookingReference.Contains(search)) ||
                (b.User.Email != null && b.User.Email.Contains(search)) ||
                (b.User.FirstName + " " + b.User.LastName).Contains(search));

        var total = await query.CountAsync();
        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new
            {
                b.Id,
                b.BookingReference,
                GuestName = b.User.FirstName + " " + b.User.LastName,
                GuestEmail = b.User.Email,
                HotelName = b.Hotel.Name,
                HotelCity  = b.Hotel.City,
                RoomName   = b.Room.RoomCategory != null ? b.Room.RoomCategory.Name : b.Room.RoomNumber,
                b.CheckInDate,
                b.CheckOutDate,
                b.Adults,
                b.Children,
                b.BookingStatus,
                b.FinalAmount,
                b.ConciergeFee,
                b.Currency,
                b.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, bookings });
    }

    // ─── Update Booking Status ────────────────────────────────────────────────
    [HttpPatch("bookings/{id}/status")]
    public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] UpdateBookingStatusDto dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();

        booking.BookingStatus = dto.Status;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Status updated", bookingId = id, status = dto.Status });
    }

    // ─── All Hotels ────────────────────────────────────────────────────────────
    [HttpGet("hotels")]
    public async Task<IActionResult> GetAllHotels()
    {
        var hotels = await _hotelService.GetAllHotelsAsync();
        return Ok(hotels);
    }

    // ─── Toggle Hotel Active ───────────────────────────────────────────────────
    [HttpPatch("hotels/{id}/toggle")]
    public async Task<IActionResult> ToggleHotelActive(int id)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();
        hotel.IsActive = !hotel.IsActive;
        await _context.SaveChangesAsync();
        return Ok(new { hotelId = id, isActive = hotel.IsActive });
    }

    // ─── All Users ─────────────────────────────────────────────────────────────
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _context.Users.CountAsync();
        var users = await _context.Users
            .Include(u => u.Role)
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.PhoneNumber,
                Role = u.Role != null ? u.Role.Name : "Customer",
                u.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, users });
    }

    // ─── All Amenities ─────────────────────────────────────────────────────────
    [HttpGet("amenities")]
    public async Task<IActionResult> GetAllAmenities()
    {
        var amenities = await _context.Amenities
            .Select(a => new { a.Id, a.Name, a.Type })
            .ToListAsync();
        return Ok(amenities);
    }
}

public class UpdateBookingStatusDto
{
    public string Status { get; set; } = null!;
}

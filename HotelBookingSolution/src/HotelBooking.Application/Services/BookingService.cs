using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IMapper _mapper;

    public BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository, IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _mapper = mapper;
    }

    public async Task<BookingDetailDto> CreateBookingAsync(CreateBookingDto dto, int userId)
    {
        // 1. Validate Room Availability
        var isBooked = await _bookingRepository.HasOverlappingBookingsAsync(dto.RoomId, dto.CheckInDate, dto.CheckOutDate);
        if (isBooked)
        {
            throw new Exception("Room is not available for the selected dates.");
        }

        var room = await _roomRepository.GetByIdAsync(dto.RoomId);
        if (room == null || room.HotelId != dto.HotelId)
        {
            throw new Exception("Invalid room or hotel selected.");
        }

        // We need RoomCategory to get price. Getting rooms by hotel includes it.
        var fullRoom = (await _roomRepository.GetRoomsByHotelAsync(dto.HotelId)).FirstOrDefault(r => r.Id == room.Id);
        var pricePerNight = fullRoom?.RoomCategory?.BasePricePerNight ?? 0;
        var nights = (dto.CheckOutDate - dto.CheckInDate).Days;
        if (nights <= 0) nights = 1;

        var baseAmount = pricePerNight * nights;
        var tax = baseAmount * 0.1m; // 10% tax example
        var final = baseAmount + tax;

        // 2. Generate Reference (BK- + first 8 chars of uppercase GUID)
        var reference = "BK-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

        var booking = new Booking
        {
            BookingReference = reference,
            UserId = userId,
            HotelId = dto.HotelId,
            RoomId = dto.RoomId,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            Adults = dto.Adults,
            Children = dto.Children,
            NumberOfGuests = dto.Adults + dto.Children,
            BaseAmount = baseAmount,
            TaxAmount = tax,
            DiscountAmount = 0,
            FinalAmount = final,
            SpecialRequests = dto.SpecialRequests,
            BookingStatus = BookingStatus.Confirmed.ToString(),
            CreatedAt = DateTime.UtcNow,
            ConfirmedAt = DateTime.UtcNow
        };

        var created = await _bookingRepository.AddAsync(booking);
        
        // Fetch full booking for mapping
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
        var fullBooking = bookings.First(b => b.Id == created.Id);

        return _mapper.Map<BookingDetailDto>(fullBooking);
    }

    public async Task<BookingDetailDto?> GetBookingAsync(int id, int userId)
    {
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
        var booking = bookings.FirstOrDefault(b => b.Id == id);
        return booking != null ? _mapper.Map<BookingDetailDto>(booking) : null;
    }

    public async Task<IEnumerable<BookingDetailDto>> GetUserBookingsAsync(int userId)
    {
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
        return bookings.Select(b => _mapper.Map<BookingDetailDto>(b));
    }

    public async Task CancelBookingAsync(int id, int userId)
    {
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
        var booking = bookings.FirstOrDefault(b => b.Id == id);
        if (booking == null)
        {
            throw new Exception("Booking not found.");
        }

        booking.BookingStatus = BookingStatus.Cancelled.ToString();
        booking.CancelledAt = DateTime.UtcNow;
        
        await _bookingRepository.UpdateAsync(booking);
    }
}

using System;

namespace HotelBooking.Application.DTOs;

public class CreateBookingDto
{
    public int HotelId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int Adults { get; set; }
    public int Children { get; set; }
    public string? SpecialRequests { get; set; }
}

public class BookingDetailDto
{
    public int Id { get; set; }
    public string? BookingReference { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = null!;
    public int RoomId { get; set; }
    public string RoomName { get; set; } = null!;
    
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public int? Adults { get; set; }
    public int? Children { get; set; }
    
    public decimal? BaseAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? FinalAmount { get; set; }
    public decimal ConciergeFee { get; set; }
    public string Currency { get; set; } = "USD";
    
    public string? BookingStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}

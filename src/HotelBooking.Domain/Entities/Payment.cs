using System;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public class Payment : BaseEntity
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    
    public string? TransactionReference { get; set; }
    public decimal? Amount { get; set; }
    public string? PaymentMethod { get; set; } // Kept as string to map to DB varchar explicitly 
    public string? PaymentStatus { get; set; }
    public DateTime? PaidAt { get; set; }
}

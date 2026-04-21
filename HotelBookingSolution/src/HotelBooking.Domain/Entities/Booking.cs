using System;
using System.Collections.Generic;

namespace HotelBooking.Domain.Entities;

public class Booking : BaseEntity
{
    public string? BookingReference { get; set; }
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;
    
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public int? NumberOfGuests { get; set; }
    
    public decimal? BaseAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? FinalAmount { get; set; }
    
    public string? BookingStatus { get; set; } // Kept as string to accommodate DB varchar without conversion issues if desired, or map to enum later
    
    public int? PromotionId { get; set; }
    public Promotion? Promotion { get; set; }
    
    // Missing columns from requirement
    public string? SpecialRequests { get; set; }
    public decimal ConciergeFee { get; set; } = 0.00m;
    public string Currency { get; set; } = "USD";
    
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    // Navigation properties
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

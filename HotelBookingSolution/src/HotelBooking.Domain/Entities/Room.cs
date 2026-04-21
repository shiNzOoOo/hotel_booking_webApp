using System.Collections.Generic;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public class Room : BaseEntity
{
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;
    
    public int RoomCategoryId { get; set; }
    public RoomCategory RoomCategory { get; set; } = null!;
    
    public string? RoomNumber { get; set; }
    public int? Floor { get; set; }
    public RoomStatus? Status { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<RoomAmenity> RoomAmenities { get; set; } = new List<RoomAmenity>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

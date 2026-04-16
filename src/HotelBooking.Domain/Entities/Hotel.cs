using System;
using System.Collections.Generic;

namespace HotelBooking.Domain.Entities;

public class Hotel : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? ZipCode { get; set; }
    public decimal? StarRating { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public bool IsActive { get; set; } = true;
    public string? HotelCode { get; set; }
    
    // Navigation properties
    public ICollection<RoomCategory> RoomCategories { get; set; } = new List<RoomCategory>();
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<HotelAmenity> HotelAmenities { get; set; } = new List<HotelAmenity>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

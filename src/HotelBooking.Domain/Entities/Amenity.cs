using System.Collections.Generic;

namespace HotelBooking.Domain.Entities;

public class Amenity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Type { get; set; }
    
    // Navigation properties
    public ICollection<HotelAmenity> HotelAmenities { get; set; } = new List<HotelAmenity>();
    public ICollection<RoomAmenity> RoomAmenities { get; set; } = new List<RoomAmenity>();
}

using System.Collections.Generic;

namespace HotelBooking.Domain.Entities;

public class RoomCategory : BaseEntity
{
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;
    
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int? MaxAdults { get; set; }
    public int? MaxChildren { get; set; }
    public decimal? BasePricePerNight { get; set; }
    public int? Capacity { get; set; }
    
    // Navigation properties
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}

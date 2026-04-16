using System;
using System.Collections.Generic;

namespace HotelBooking.Application.DTOs;

public class HotelSearchRequestDto
{
    public string? Location { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<int>? Amenities { get; set; }
    public int? Adults { get; set; }
    public int? Children { get; set; }
}

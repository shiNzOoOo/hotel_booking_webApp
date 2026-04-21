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
    public List<int>? AmenityIds { get; set; }
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public decimal? MinStarRating { get; set; }
    public string? SortBy { get; set; }  // "price_asc" | "price_desc" | "rating_desc"
}


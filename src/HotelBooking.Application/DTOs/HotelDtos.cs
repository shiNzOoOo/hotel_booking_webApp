using System;
using System.Collections.Generic;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs;

public class HotelListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
    public string? Country { get; set; }
    public decimal? StarRating { get; set; }
    public string? HotelCode { get; set; }
    public decimal? StartingPrice { get; set; }
    public bool IsFullyBooked { get; set; }
    public List<AmenityDto> Amenities { get; set; } = new();
}

public class HotelDetailDto : HotelListDto
{
    public string? Description { get; set; }
    public string? State { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? ZipCode { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public List<RoomCategoryDto> RoomCategories { get; set; } = new();
}

public class CreateHotelDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public decimal? StarRating { get; set; }
}

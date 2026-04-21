using System;
using System.Collections.Generic;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs;

public class RoomCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int? MaxAdults { get; set; }
    public int? MaxChildren { get; set; }
    public decimal? BasePricePerNight { get; set; }
    public int? Capacity { get; set; }
}

public class RoomDto
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int RoomCategoryId { get; set; }
    public string? RoomNumber { get; set; }
    public int? Floor { get; set; }
    public string? Status { get; set; } 
    public RoomCategoryDto? RoomCategory { get; set; }
}

public class AvailableRoomDto : RoomDto
{
    public decimal FinalPricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;
}

public class AmenityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Type { get; set; }
}

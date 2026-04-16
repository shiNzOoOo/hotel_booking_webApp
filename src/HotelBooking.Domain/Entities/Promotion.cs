using System;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities;

public class Promotion : BaseEntity
{
    public string Code { get; set; } = null!;
    public DiscountType? DiscountType { get; set; }
    public decimal? DiscountValue { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
}

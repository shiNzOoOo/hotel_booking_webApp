using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Infrastructure.Data.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasIndex(h => h.HotelCode).IsUnique();
        builder.Property(h => h.IsActive).HasDefaultValue(true);
    }
}

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.Property(r => r.Status)
            .HasConversion(
                v => v.ToString(),
                v => (RoomStatus)System.Enum.Parse(typeof(RoomStatus), v));
                
        builder.Property(r => r.IsActive).HasDefaultValue(true);
    }
}

public class RoomCategoryConfiguration : IEntityTypeConfiguration<RoomCategory>
{
    public void Configure(EntityTypeBuilder<RoomCategory> builder)
    {
        // One to many
        builder.HasOne(rc => rc.Hotel)
            .WithMany(h => h.RoomCategories)
            .HasForeignKey(rc => rc.HotelId);
    }
}

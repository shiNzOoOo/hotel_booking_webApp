using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasIndex(b => b.BookingReference).IsUnique();
        
        builder.Property(b => b.ConciergeFee)
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0.00m);
            
        builder.Property(b => b.Currency)
            .HasColumnType("char(3)")
            .HasDefaultValue("USD")
            .HasMaxLength(3);
            
        builder.Property(b => b.BaseAmount).HasColumnType("decimal(10,2)");
        builder.Property(b => b.DiscountAmount).HasColumnType("decimal(10,2)");
        builder.Property(b => b.TaxAmount).HasColumnType("decimal(10,2)");
        builder.Property(b => b.FinalAmount).HasColumnType("decimal(10,2)");
        
        builder.Property(b => b.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        // Nullable foreign key for promotion
        builder.HasOne(b => b.Promotion)
            .WithMany()
            .HasForeignKey(b => b.PromotionId)
            .IsRequired(false);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount).HasColumnType("decimal(10,2)");
    }
}

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasIndex(p => p.Code).IsUnique();
        
        builder.Property(p => p.DiscountValue).HasColumnType("decimal(10,2)");
        
        builder.Property(p => p.DiscountType)
            .HasConversion(
                v => v.ToString(),
                v => (HotelBooking.Domain.Enums.DiscountType)System.Enum.Parse(typeof(HotelBooking.Domain.Enums.DiscountType), v));
    }
}

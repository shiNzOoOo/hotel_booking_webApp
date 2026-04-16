using System;
using System.Linq;
using System.Threading.Tasks;
using HotelBooking.Domain.Constants;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBooking.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HotelBookingDbContext>();
        
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        if (!await context.Roles.AnyAsync())
        {
            await context.Roles.AddRangeAsync(
                new Role { Name = RoleConstants.Admin },
                new Role { Name = RoleConstants.Customer }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync())
        {
            var adminRole = await context.Roles.FirstAsync(r => r.Name == RoleConstants.Admin);
            await context.Users.AddAsync(new User
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@editorialconcierge.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), // default password
                RoleId = adminRole.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }

        if (!await context.Hotels.AnyAsync())
        {
            var hotel1 = new Hotel
            {
                HotelCode = "ITA-0001",
                Name = "Palazzo di Sogni",
                Description = "Rising above the cobblestone streets of the Oltrarno district, Palazzo di Sogni is more than a hotel—it is a living journal of Italian heritage.",
                City = "Florence",
                State = "Tuscany",
                Country = "Italy",
                StarRating = 4.9m,
                CheckInTime = new TimeSpan(15, 0, 0),
                CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };
            
            var hotel2 = new Hotel
            {
                HotelCode = "USA-0001",
                Name = "The Plaza",
                Description = "Secure your curated experience at The Plaza, Central Park South.",
                City = "New York",
                State = "NY",
                Country = "United States",
                StarRating = 4.8m,
                CheckInTime = new TimeSpan(15, 0, 0),
                CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };
            
            await context.Hotels.AddRangeAsync(hotel1, hotel2);
            await context.SaveChangesAsync();
            
            // Add Room Categories
            var category1 = new RoomCategory
            {
                HotelId = hotel1.Id,
                Name = "Superior Courtyard Room",
                BasePricePerNight = 450m,
                MaxAdults = 2,
                Capacity = 2
            };
            
            var category2 = new RoomCategory
            {
                HotelId = hotel1.Id,
                Name = "Renaissance Grand Suite",
                BasePricePerNight = 1200m,
                MaxAdults = 3,
                Capacity = 3
            };
            
            await context.RoomCategories.AddRangeAsync(category1, category2);
            await context.SaveChangesAsync();
            
            // Add Rooms
            await context.Rooms.AddRangeAsync(
                new Room { HotelId = hotel1.Id, RoomCategoryId = category1.Id, RoomNumber = "101", Floor = 1, Status = RoomStatus.Available },
                new Room { HotelId = hotel1.Id, RoomCategoryId = category1.Id, RoomNumber = "102", Floor = 1, Status = RoomStatus.Available },
                new Room { HotelId = hotel1.Id, RoomCategoryId = category2.Id, RoomNumber = "105", Floor = 1, Status = RoomStatus.Available }
            );
            await context.SaveChangesAsync();
        }
    }
}

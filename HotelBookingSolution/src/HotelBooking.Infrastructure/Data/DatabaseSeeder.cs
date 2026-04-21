using System;
using System.Collections.Generic;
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

        // ─── Roles ────────────────────────────────────────────────────────────
        if (!await context.Roles.AnyAsync())
        {
            await context.Roles.AddRangeAsync(
                new Role { Name = RoleConstants.Admin },
                new Role { Name = RoleConstants.Customer }
            );
            await context.SaveChangesAsync();
        }

        // ─── Users ────────────────────────────────────────────────────────────
        if (!await context.Users.AnyAsync())
        {
            var adminRole    = await context.Roles.FirstAsync(r => r.Name == RoleConstants.Admin);
            var customerRole = await context.Roles.FirstAsync(r => r.Name == RoleConstants.Customer);

            await context.Users.AddRangeAsync(
                new User
                {
                    FirstName = "System", LastName = "Admin",
                    Email = "admin@editorialconcierge.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    RoleId = adminRole.Id,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    FirstName = "Jane", LastName = "Doe",
                    Email = "jane.doe@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Guest@123"),
                    RoleId = customerRole.Id, PhoneNumber = "+1 555-0101",
                    CreatedAt = DateTime.UtcNow.AddDays(-90), UpdatedAt = DateTime.UtcNow.AddDays(-90)
                },
                new User
                {
                    FirstName = "John", LastName = "Smith",
                    Email = "john.smith@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Guest@123"),
                    RoleId = customerRole.Id, PhoneNumber = "+1 555-0102",
                    CreatedAt = DateTime.UtcNow.AddDays(-60), UpdatedAt = DateTime.UtcNow.AddDays(-60)
                },
                new User
                {
                    FirstName = "Alice", LastName = "Johnson",
                    Email = "alice.j@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Guest@123"),
                    RoleId = customerRole.Id, PhoneNumber = "+44 20 7000 0001",
                    CreatedAt = DateTime.UtcNow.AddDays(-30), UpdatedAt = DateTime.UtcNow.AddDays(-30)
                }
            );
            await context.SaveChangesAsync();
        }

        // ─── Amenities (master list) ────────────────────────────────────────
        if (!await context.Amenities.AnyAsync())
        {
            await context.Amenities.AddRangeAsync(
                new Amenity { Name = "Private Beach",       Type = "Leisure" },
                new Amenity { Name = "Infinity Pool",       Type = "Leisure" },
                new Amenity { Name = "Spa & Wellness",      Type = "Wellness" },
                new Amenity { Name = "Michelin Dining",     Type = "Dining" },
                new Amenity { Name = "Ski-in / Ski-out",   Type = "Sport" },
                new Amenity { Name = "Helipad",             Type = "Transport" },
                new Amenity { Name = "Private Chef",        Type = "Dining" },
                new Amenity { Name = "Safari Tours",        Type = "Experience" },
                new Amenity { Name = "Rooftop Bar",         Type = "Dining" },
                new Amenity { Name = "Concierge 24/7",      Type = "Service" },
                new Amenity { Name = "Butler Service",      Type = "Service" },
                new Amenity { Name = "Fitness Centre",      Type = "Wellness" },
                new Amenity { Name = "Free Wi-Fi",          Type = "Connectivity" },
                new Amenity { Name = "Airport Transfer",    Type = "Transport" },
                new Amenity { Name = "Pet Friendly",        Type = "Policy" },
                new Amenity { Name = "Business Lounge",     Type = "Business" },
                new Amenity { Name = "Yoga Studio",         Type = "Wellness" },
                new Amenity { Name = "Outdoor Pool",        Type = "Leisure" },
                new Amenity { Name = "Kids Club",           Type = "Family" },
                new Amenity { Name = "Wine Cellar",         Type = "Dining" }
            );
            await context.SaveChangesAsync();
        }

        // ─── Hotels ────────────────────────────────────────────────────────────
        if (!await context.Hotels.AnyAsync())
        {
            var amenities = await context.Amenities.ToListAsync();
            Amenity A(string name) => amenities.First(a => a.Name == name);

            // ── Hotel 1: Palazzo di Sogni – Florence
            var h1 = new Hotel
            {
                HotelCode = "ITA-0001", Name = "Palazzo di Sogni",
                Description = "Rising above the cobblestone streets of the Oltrarno district, Palazzo di Sogni is more than a hotel—it is a living journal of Italian heritage. Each of its 28 suites has been individually designed to honour the Renaissance masters whose studios once occupied these very walls.",
                City = "Florence", State = "Tuscany", Country = "Italy",
                AddressLine1 = "Via dei Servi 38", ZipCode = "50122",
                StarRating = 4.9m,
                CheckInTime = new TimeSpan(15, 0, 0), CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };

            // ── Hotel 2: The Plaza – New York
            var h2 = new Hotel
            {
                HotelCode = "USA-0001", Name = "The Grand Central",
                Description = "An icon reborn. Positioned at the heart of Manhattan, The Grand Central blends Beaux-Arts grandeur with razor-sharp contemporary design. Its 240 rooms trace the arc of the city's skyline, offering panoramic views of Central Park from every floor above the 18th.",
                City = "New York", State = "NY", Country = "United States",
                AddressLine1 = "768 Fifth Avenue", ZipCode = "10019",
                StarRating = 4.8m,
                CheckInTime = new TimeSpan(16, 0, 0), CheckOutTime = new TimeSpan(12, 0, 0),
                IsActive = true
            };

            // ── Hotel 3: Alpine Zenith Lodge – Swiss Alps
            var h3 = new Hotel
            {
                HotelCode = "CHE-0001", Name = "Alpine Zenith Lodge",
                Description = "Perched at 2,100 metres above the Bernese Oberland Valley, Alpine Zenith Lodge is skiing's most quietly confident address. Arrive by helicopter or private cable car, then surrender to a world where the only sound is wind and powder.",
                City = "Grindelwald", State = "Bern", Country = "Switzerland",
                AddressLine1 = "Gletscherweg 22", ZipCode = "3818",
                StarRating = 5.0m,
                CheckInTime = new TimeSpan(15, 0, 0), CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };

            // ── Hotel 4: Savanna Silk Camp – Tanzania
            var h4 = new Hotel
            {
                HotelCode = "TZA-0001", Name = "Savanna Silk Camp",
                Description = "Twelve tented suites set on a private 50,000-acre concession bordering the Serengeti ecosystem. Savanna Silk Camp redefines the safari experience: vintage canvas and hand-poured terrazzo floors, with the great migration playing out just beyond your canvas walls.",
                City = "Serengeti", State = "Mara", Country = "Tanzania",
                StarRating = 4.8m,
                CheckInTime = new TimeSpan(12, 0, 0), CheckOutTime = new TimeSpan(10, 0, 0),
                IsActive = true
            };

            // ── Hotel 5: Riad Saffron – Morocco
            var h5 = new Hotel
            {
                HotelCode = "MAR-0001", Name = "Riad Saffron",
                Description = "Hidden behind an unassuming wooden door in Marrakech's ancient medina, Riad Saffron is a 14-room sanctuary of zellige tilework, hand-carved cedar ceilings, and rose-petal pools. A world of slow luxury insulated from the market's beautiful chaos.",
                City = "Marrakech", State = "Marrakech-Safi", Country = "Morocco",
                AddressLine1 = "Derb el Cadi 7, Mouassine", ZipCode = "40000",
                StarRating = 4.7m,
                CheckInTime = new TimeSpan(14, 0, 0), CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };

            // ── Hotel 6: The Kyoto Residence – Japan
            var h6 = new Hotel
            {
                HotelCode = "JPN-0001", Name = "The Kyoto Residence",
                Description = "A converted 17th-century samurai estate in Kyoto's Higashiyama district. Just nine rooms, each with private wood-fired cypress baths and garden views that change with every season. The quietest five stars in all of Asia.",
                City = "Kyoto", State = "Kinki", Country = "Japan",
                AddressLine1 = "3-chome Shinbashi, Higashiyama",
                StarRating = 4.9m,
                CheckInTime = new TimeSpan(15, 0, 0), CheckOutTime = new TimeSpan(11, 0, 0),
                IsActive = true
            };

            await context.Hotels.AddRangeAsync(h1, h2, h3, h4, h5, h6);
            await context.SaveChangesAsync();

            // ─── Room Categories ──────────────────────────────────────────────
            var cat_h1_court = new RoomCategory { HotelId = h1.Id, Name = "Superior Courtyard Room", Description = "Overlooking our private courtyard garden.", BasePricePerNight = 450m, MaxAdults = 2, MaxChildren = 1, Capacity = 2 };
            var cat_h1_suite = new RoomCategory { HotelId = h1.Id, Name = "Renaissance Grand Suite", Description = "Dedicated living room, frescoed ceilings.", BasePricePerNight = 1200m, MaxAdults = 3, MaxChildren = 2, Capacity = 3 };
            var cat_h1_pent  = new RoomCategory { HotelId = h1.Id, Name = "Penthouse Loggia",        Description = "Private rooftop terrace, panoramic Duomo views.", BasePricePerNight = 2800m, MaxAdults = 4, MaxChildren = 2, Capacity = 4 };

            var cat_h2_delu  = new RoomCategory { HotelId = h2.Id, Name = "Deluxe City View",        Description = "Floor-to-ceiling windows over Manhattan.", BasePricePerNight = 950m,  MaxAdults = 2, MaxChildren = 1, Capacity = 2 };
            var cat_h2_park  = new RoomCategory { HotelId = h2.Id, Name = "Central Park Suite",      Description = "Direct park views, separate living area.", BasePricePerNight = 2200m, MaxAdults = 3, MaxChildren = 2, Capacity = 3 };
            var cat_h2_pres  = new RoomCategory { HotelId = h2.Id, Name = "Presidential Corner Suite", Description = "Full corner aspect, butler-prepared turn-down.", BasePricePerNight = 5500m, MaxAdults = 4, MaxChildren = 2, Capacity = 4 };

            var cat_h3_mtn   = new RoomCategory { HotelId = h3.Id, Name = "Mountain-View Chalet Room", Description = "Stone fireplace, ski valet.", BasePricePerNight = 1800m, MaxAdults = 2, MaxChildren = 2, Capacity = 2 };
            var cat_h3_pent  = new RoomCategory { HotelId = h3.Id, Name = "Summit Penthouse",        Description = "Private outdoor hot tub overlooking eternal snow.", BasePricePerNight = 5500m, MaxAdults = 4, MaxChildren = 2, Capacity = 4 };

            var cat_h4_tent  = new RoomCategory { HotelId = h4.Id, Name = "Deluxe Safari Tent",      Description = "Private deck, butler service, bush views.", BasePricePerNight = 1600m, MaxAdults = 2, MaxChildren = 1, Capacity = 2 };
            var cat_h4_fam   = new RoomCategory { HotelId = h4.Id, Name = "Family Savanna Suite",    Description = "Two tents connected, dedicated guide.", BasePricePerNight = 2800m, MaxAdults = 4, MaxChildren = 4, Capacity = 6 };

            var cat_h5_std   = new RoomCategory { HotelId = h5.Id, Name = "Classic Room",            Description = "Zellige tiles, arched windows, riad garden view.", BasePricePerNight = 350m, MaxAdults = 2, MaxChildren = 1, Capacity = 2 };
            var cat_h5_suit  = new RoomCategory { HotelId = h5.Id, Name = "Pasha Suite",             Description = "Private plunge pool, cedar carved sitting room.", BasePricePerNight = 850m, MaxAdults = 2, MaxChildren = 2, Capacity = 3 };

            var cat_h6_trad  = new RoomCategory { HotelId = h6.Id, Name = "Traditional Machiya Room", Description = "Tatami floors, sliding shoji screens, garden bath.", BasePricePerNight = 800m, MaxAdults = 2, MaxChildren = 0, Capacity = 2 };
            var cat_h6_mast  = new RoomCategory { HotelId = h6.Id, Name = "Samurai Master Suite", Description = "Private garden, heated cypress bath, kaiseki dinner.", BasePricePerNight = 2400m, MaxAdults = 2, MaxChildren = 1, Capacity = 2 };

            await context.RoomCategories.AddRangeAsync(
                cat_h1_court, cat_h1_suite, cat_h1_pent,
                cat_h2_delu,  cat_h2_park,  cat_h2_pres,
                cat_h3_mtn,   cat_h3_pent,
                cat_h4_tent,  cat_h4_fam,
                cat_h5_std,   cat_h5_suit,
                cat_h6_trad,  cat_h6_mast
            );
            await context.SaveChangesAsync();

            // ─── Rooms ────────────────────────────────────────────────────────
            var rooms = new List<Room>
            {
                // Hotel 1
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_court.Id, RoomNumber = "101", Floor = 1, Status = RoomStatus.Available },
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_court.Id, RoomNumber = "102", Floor = 1, Status = RoomStatus.Available },
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_court.Id, RoomNumber = "103", Floor = 1, Status = RoomStatus.Available },
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_suite.Id, RoomNumber = "201", Floor = 2, Status = RoomStatus.Available },
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_suite.Id, RoomNumber = "202", Floor = 2, Status = RoomStatus.Available },
                new Room { HotelId = h1.Id, RoomCategoryId = cat_h1_pent.Id,  RoomNumber = "P01", Floor = 4, Status = RoomStatus.Available },
                // Hotel 2
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_delu.Id,  RoomNumber = "801", Floor = 8,  Status = RoomStatus.Available },
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_delu.Id,  RoomNumber = "802", Floor = 8,  Status = RoomStatus.Available },
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_delu.Id,  RoomNumber = "803", Floor = 8,  Status = RoomStatus.Available },
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_park.Id,  RoomNumber = "1801",Floor = 18, Status = RoomStatus.Available },
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_park.Id,  RoomNumber = "1802",Floor = 18, Status = RoomStatus.Available },
                new Room { HotelId = h2.Id, RoomCategoryId = cat_h2_pres.Id,  RoomNumber = "PH01",Floor = 24, Status = RoomStatus.Available },
                // Hotel 3
                new Room { HotelId = h3.Id, RoomCategoryId = cat_h3_mtn.Id,   RoomNumber = "101", Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h3.Id, RoomCategoryId = cat_h3_mtn.Id,   RoomNumber = "102", Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h3.Id, RoomCategoryId = cat_h3_pent.Id,  RoomNumber = "PH01",Floor = 5,  Status = RoomStatus.Available },
                // Hotel 4
                new Room { HotelId = h4.Id, RoomCategoryId = cat_h4_tent.Id,  RoomNumber = "T01", Floor = 0,  Status = RoomStatus.Available },
                new Room { HotelId = h4.Id, RoomCategoryId = cat_h4_tent.Id,  RoomNumber = "T02", Floor = 0,  Status = RoomStatus.Available },
                new Room { HotelId = h4.Id, RoomCategoryId = cat_h4_tent.Id,  RoomNumber = "T03", Floor = 0,  Status = RoomStatus.Available },
                new Room { HotelId = h4.Id, RoomCategoryId = cat_h4_fam.Id,   RoomNumber = "F01", Floor = 0,  Status = RoomStatus.Available },
                // Hotel 5
                new Room { HotelId = h5.Id, RoomCategoryId = cat_h5_std.Id,   RoomNumber = "01",  Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h5.Id, RoomCategoryId = cat_h5_std.Id,   RoomNumber = "02",  Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h5.Id, RoomCategoryId = cat_h5_std.Id,   RoomNumber = "03",  Floor = 2,  Status = RoomStatus.Available },
                new Room { HotelId = h5.Id, RoomCategoryId = cat_h5_suit.Id,  RoomNumber = "PS1", Floor = 3,  Status = RoomStatus.Available },
                // Hotel 6
                new Room { HotelId = h6.Id, RoomCategoryId = cat_h6_trad.Id,  RoomNumber = "A1",  Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h6.Id, RoomCategoryId = cat_h6_trad.Id,  RoomNumber = "A2",  Floor = 1,  Status = RoomStatus.Available },
                new Room { HotelId = h6.Id, RoomCategoryId = cat_h6_mast.Id,  RoomNumber = "M1",  Floor = 2,  Status = RoomStatus.Available },
            };
            await context.Rooms.AddRangeAsync(rooms);
            await context.SaveChangesAsync();

            // ─── Hotel Amenities (link table) ─────────────────────────────────
            var hotelAmenities = new List<HotelAmenity>
            {
                // H1 Florence
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Spa & Wellness").Id },
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Michelin Dining").Id },
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Concierge 24/7").Id },
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Wine Cellar").Id },
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Free Wi-Fi").Id },
                new HotelAmenity { HotelId = h1.Id, AmenityId = A("Fitness Centre").Id },
                // H2 New York
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Rooftop Bar").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Infinity Pool").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Spa & Wellness").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Concierge 24/7").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Free Wi-Fi").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Business Lounge").Id },
                new HotelAmenity { HotelId = h2.Id, AmenityId = A("Butler Service").Id },
                // H3 Switzerland
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Ski-in / Ski-out").Id },
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Helipad").Id },
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Private Chef").Id },
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Spa & Wellness").Id },
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Yoga Studio").Id },
                new HotelAmenity { HotelId = h3.Id, AmenityId = A("Concierge 24/7").Id },
                // H4 Tanzania
                new HotelAmenity { HotelId = h4.Id, AmenityId = A("Safari Tours").Id },
                new HotelAmenity { HotelId = h4.Id, AmenityId = A("Butler Service").Id },
                new HotelAmenity { HotelId = h4.Id, AmenityId = A("Private Chef").Id },
                new HotelAmenity { HotelId = h4.Id, AmenityId = A("Concierge 24/7").Id },
                new HotelAmenity { HotelId = h4.Id, AmenityId = A("Airport Transfer").Id },
                // H5 Morocco
                new HotelAmenity { HotelId = h5.Id, AmenityId = A("Infinity Pool").Id },
                new HotelAmenity { HotelId = h5.Id, AmenityId = A("Spa & Wellness").Id },
                new HotelAmenity { HotelId = h5.Id, AmenityId = A("Private Chef").Id },
                new HotelAmenity { HotelId = h5.Id, AmenityId = A("Concierge 24/7").Id },
                new HotelAmenity { HotelId = h5.Id, AmenityId = A("Free Wi-Fi").Id },
                // H6 Japan
                new HotelAmenity { HotelId = h6.Id, AmenityId = A("Yoga Studio").Id },
                new HotelAmenity { HotelId = h6.Id, AmenityId = A("Spa & Wellness").Id },
                new HotelAmenity { HotelId = h6.Id, AmenityId = A("Butler Service").Id },
                new HotelAmenity { HotelId = h6.Id, AmenityId = A("Concierge 24/7").Id },
                new HotelAmenity { HotelId = h6.Id, AmenityId = A("Michelin Dining").Id },
            };
            await context.HotelAmenities.AddRangeAsync(hotelAmenities);
            await context.SaveChangesAsync();

            // ─── Sample Bookings ─────────────────────────────────────────────
            var users = await context.Users.ToListAsync();
            var jane  = users.First(u => u.Email == "jane.doe@example.com");
            var john  = users.First(u => u.Email == "john.smith@example.com");
            var alice = users.First(u => u.Email == "alice.j@example.com");

            var dbRooms = await context.Rooms.ToListAsync();
            Room Rm(int hotelId, string num) => dbRooms.First(r => r.HotelId == hotelId && r.RoomNumber == num);

            var bookings = new List<Booking>
            {
                new Booking
                {
                    BookingReference = "AZR-8492X",
                    UserId = jane.Id, HotelId = h1.Id, RoomId = Rm(h1.Id, "201").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(10), CheckOutDate = DateTime.UtcNow.AddDays(16),
                    Adults = 2, Children = 0,
                    BaseAmount = 7200m, TaxAmount = 864m, FinalAmount = 8064m, ConciergeFee = 250m,
                    BookingStatus = "Confirmed",
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new Booking
                {
                    BookingReference = "SVN-9912C",
                    UserId = john.Id, HotelId = h4.Id, RoomId = Rm(h4.Id, "T01").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(30), CheckOutDate = DateTime.UtcNow.AddDays(34),
                    Adults = 2, Children = 0,
                    BaseAmount = 6400m, TaxAmount = 768m, FinalAmount = 7168m, ConciergeFee = 200m,
                    BookingStatus = "Pending",
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Booking
                {
                    BookingReference = "ALP-2034Z",
                    UserId = alice.Id, HotelId = h3.Id, RoomId = Rm(h3.Id, "PH01").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(60), CheckOutDate = DateTime.UtcNow.AddDays(65),
                    Adults = 2, Children = 1,
                    BaseAmount = 27500m, TaxAmount = 3300m, FinalAmount = 30800m, ConciergeFee = 500m,
                    BookingStatus = "Confirmed",
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new Booking
                {
                    BookingReference = "NYC-1122B",
                    UserId = jane.Id, HotelId = h2.Id, RoomId = Rm(h2.Id, "1801").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(-20), CheckOutDate = DateTime.UtcNow.AddDays(-17),
                    Adults = 2, Children = 0,
                    BaseAmount = 6600m, TaxAmount = 792m, FinalAmount = 7392m, ConciergeFee = 200m,
                    BookingStatus = "Completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-25)
                },
                new Booking
                {
                    BookingReference = "KYO-3310J",
                    UserId = john.Id, HotelId = h6.Id, RoomId = Rm(h6.Id, "M1").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(-10), CheckOutDate = DateTime.UtcNow.AddDays(-7),
                    Adults = 2, Children = 0,
                    BaseAmount = 7200m, TaxAmount = 864m, FinalAmount = 8064m, ConciergeFee = 300m,
                    BookingStatus = "Completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new Booking
                {
                    BookingReference = "MRK-5501R",
                    UserId = alice.Id, HotelId = h5.Id, RoomId = Rm(h5.Id, "PS1").Id,
                    CheckInDate = DateTime.UtcNow.AddDays(-5), CheckOutDate = DateTime.UtcNow.AddDays(-2),
                    Adults = 2, Children = 0,
                    BaseAmount = 2550m, TaxAmount = 306m, FinalAmount = 2856m, ConciergeFee = 150m,
                    BookingStatus = "Cancelled",
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                },
            };
            await context.Bookings.AddRangeAsync(bookings);
            await context.SaveChangesAsync();
        }
    }
}

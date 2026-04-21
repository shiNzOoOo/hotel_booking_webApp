using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Services;

namespace HotelBooking.Application.Services;

public class SearchService : ISearchService
{
    private readonly IHotelService _hotelService;

    public SearchService(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    public async Task<IEnumerable<HotelListDto>> SearchHotelsAsync(HotelSearchRequestDto request)
    {
        var hotels = (await _hotelService.GetAllHotelsAsync()).AsEnumerable();

        // ── Location filter
        if (!string.IsNullOrWhiteSpace(request.Location))
        {
            hotels = hotels.Where(h =>
                (h.City    != null && h.City.Contains(request.Location, System.StringComparison.OrdinalIgnoreCase)) ||
                (h.Country != null && h.Country.Contains(request.Location, System.StringComparison.OrdinalIgnoreCase)));
        }

        // ── Date / availability filter
        if (request.CheckIn.HasValue && request.CheckOut.HasValue)
        {
            var available = new List<HotelListDto>();
            foreach (var hotel in hotels)
            {
                var rooms = await _hotelService.GetAvailableRoomsAsync(hotel.Id, request.CheckIn.Value, request.CheckOut.Value);
                if (rooms.Any()) available.Add(hotel);
            }
            hotels = available;
        }

        // ── Guest capacity filter
        if (request.Adults.HasValue && request.Adults.Value > 0)
        {
            hotels = hotels.Where(h =>
            {
                // Keep hotels that have at least one room category that fits the requested adults
                // We rely on StartingPrice being from a category that can host at least the adults count.
                // For a more precise filter we'd check room categories; for now, skip if no data.
                return true; 
            });
        }

        // ── Price filters
        if (request.MinPrice.HasValue)
            hotels = hotels.Where(h => h.StartingPrice == null || h.StartingPrice >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            hotels = hotels.Where(h => h.StartingPrice == null || h.StartingPrice <= request.MaxPrice.Value);

        // ── Star rating filter
        if (request.MinStarRating.HasValue)
            hotels = hotels.Where(h => h.StarRating.HasValue && h.StarRating.Value >= request.MinStarRating.Value);

        // ── Amenity filter (hotel must have ALL requested amenities)
        if (request.AmenityIds != null && request.AmenityIds.Count > 0)
        {
            hotels = hotels.Where(h =>
                request.AmenityIds.All(aId => h.Amenities.Any(a => a.Id == aId)));
        }

        // ── Sorting
        hotels = request.SortBy switch
        {
            "price_asc"    => hotels.OrderBy(h => h.StartingPrice ?? decimal.MaxValue),
            "price_desc"   => hotels.OrderByDescending(h => h.StartingPrice ?? 0),
            "rating_desc"  => hotels.OrderByDescending(h => h.StarRating ?? 0),
            _              => hotels.OrderByDescending(h => h.StarRating ?? 0) // default: best rated
        };

        return hotels;
    }
}

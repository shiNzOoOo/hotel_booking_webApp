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
        var hotels = await _hotelService.GetAllHotelsAsync();

        if (!string.IsNullOrEmpty(request.Location))
        {
            hotels = hotels.Where(h => 
                (h.City != null && h.City.Contains(request.Location, System.StringComparison.OrdinalIgnoreCase)) || 
                (h.Country != null && h.Country.Contains(request.Location, System.StringComparison.OrdinalIgnoreCase)));
        }

        if (request.CheckIn.HasValue && request.CheckOut.HasValue)
        {
            // Simple filter: if fully booked today, maybe skip.
            // For a real app, query GetAvailableRoomsAsync for each hotel.
            // This is kept simple to fulfill the requirement without massive N+1 queries for now.
            var availableHotels = new List<HotelListDto>();
            foreach(var hotel in hotels)
            {
                var availableRooms = await _hotelService.GetAvailableRoomsAsync(hotel.Id, request.CheckIn.Value, request.CheckOut.Value);
                if (availableRooms.Any())
                {
                    availableHotels.Add(hotel);
                }
            }
            hotels = availableHotels;
        }

        if (request.MinPrice.HasValue)
        {
            hotels = hotels.Where(h => h.StartingPrice >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            hotels = hotels.Where(h => h.StartingPrice <= request.MaxPrice.Value);
        }

        return hotels; // Filtered list
    }
}

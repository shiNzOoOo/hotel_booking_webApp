using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBooking.Application.DTOs;

namespace HotelBooking.Application.Interfaces.Services;

public interface ISearchService
{
    Task<IEnumerable<HotelListDto>> SearchHotelsAsync(HotelSearchRequestDto request);
}

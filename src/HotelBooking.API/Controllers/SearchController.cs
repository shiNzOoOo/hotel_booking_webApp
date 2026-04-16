using System.Threading.Tasks;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet("hotels")]
    public async Task<IActionResult> SearchHotels([FromQuery] HotelSearchRequestDto request)
    {
        var results = await _searchService.SearchHotelsAsync(request);
        return Ok(results);
    }
}

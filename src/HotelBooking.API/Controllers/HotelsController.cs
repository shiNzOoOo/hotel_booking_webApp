using System;
using System.Threading.Tasks;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelsController(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllHotels()
    {
        var hotels = await _hotelService.GetAllHotelsAsync();
        return Ok(hotels);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHotelById(int id)
    {
        var hotel = await _hotelService.GetHotelByIdAsync(id);
        if (hotel == null) return NotFound();
        return Ok(hotel);
    }

    [HttpGet("{id}/room-categories")]
    public async Task<IActionResult> GetRoomCategories(int id)
    {
        var categories = await _hotelService.GetRoomCategoriesAsync(id);
        return Ok(categories);
    }

    [HttpGet("{id}/rooms")]
    public async Task<IActionResult> GetRooms(int id)
    {
        var rooms = await _hotelService.GetRoomsAsync(id);
        return Ok(rooms);
    }

    [HttpGet("{id}/available-rooms")]
    public async Task<IActionResult> GetAvailableRooms(int id, [FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
    {
        if (checkIn >= checkOut) return BadRequest("Check-out date must be after check-in date.");
        
        var availableRooms = await _hotelService.GetAvailableRoomsAsync(id, checkIn, checkOut);
        return Ok(availableRooms);
    }

    [HttpGet("{id}/amenities")]
    public async Task<IActionResult> GetHotelAmenities(int id)
    {
        var amenities = await _hotelService.GetHotelAmenitiesAsync(id);
        return Ok(amenities);
    }

    // Admin endpoints placeholder
    [HttpPost]
    public async Task<IActionResult> CreateHotel([FromBody] CreateHotelDto dto)
    {
        var created = await _hotelService.CreateHotelAsync(dto);
        return CreatedAtAction(nameof(GetHotelById), new { id = created.Id }, created);
    }
}

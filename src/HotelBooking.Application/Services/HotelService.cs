using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using HotelBooking.Application.DTOs;
using HotelBooking.Application.Interfaces.Repositories;
using HotelBooking.Application.Interfaces.Services;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _hotelRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IMapper _mapper;

    public HotelService(
        IHotelRepository hotelRepository, 
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository,
        IMapper mapper)
    {
        _hotelRepository = hotelRepository;
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<HotelListDto>> GetAllHotelsAsync()
    {
        var hotels = await _hotelRepository.GetAllAsync();
        var dtos = new List<HotelListDto>();

        foreach (var hotel in hotels)
        {
            var dto = _mapper.Map<HotelListDto>(hotel);
            
            // Calculate IsFullyBooked
            var rooms = await _roomRepository.GetRoomsByHotelAsync(hotel.Id);
            var roomCount = rooms.Count();
            
            if (roomCount > 0)
            {
                // Simple logic: if all rooms are occupied today, it's fully booked.
                // In a real scenario, this depends on requested dates. For general listing, we check today.
                int unavailableCount = 0;
                foreach(var r in rooms)
                {
                    if(await _bookingRepository.HasOverlappingBookingsAsync(r.Id, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(1)))
                    {
                        unavailableCount++;
                    }
                }
                dto.IsFullyBooked = unavailableCount >= roomCount;
                dto.StartingPrice = rooms.Min(r => r.RoomCategory.BasePricePerNight);
            }
            else
            {
                dto.IsFullyBooked = true;
                dto.StartingPrice = 0;
            }
            
            dtos.Add(dto);
        }

        return dtos;
    }

    public async Task<HotelDetailDto?> GetHotelByIdAsync(int id)
    {
        var hotel = await _hotelRepository.GetHotelWithDetailsAsync(id);
        if (hotel == null) return null;

        var dto = _mapper.Map<HotelDetailDto>(hotel);
        dto.RoomCategories = _mapper.Map<List<RoomCategoryDto>>(hotel.RoomCategories);
        dto.Amenities = hotel.HotelAmenities.Select(ha => _mapper.Map<AmenityDto>(ha.Amenity)).ToList();
        
        return dto;
    }

    public async Task<HotelDetailDto> CreateHotelAsync(CreateHotelDto dto)
    {
        var hotel = _mapper.Map<Hotel>(dto);
        hotel.IsActive = true;
        // Generate HotelCode manually for now
        hotel.HotelCode = (dto.Country?.Substring(0, 3).ToUpper() ?? "GEN") + "-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
        
        var created = await _hotelRepository.AddAsync(hotel);
        return _mapper.Map<HotelDetailDto>(created);
    }

    public async Task<IEnumerable<RoomCategoryDto>> GetRoomCategoriesAsync(int hotelId)
    {
        var hotel = await _hotelRepository.GetHotelWithDetailsAsync(hotelId);
        return hotel?.RoomCategories.Select(rc => _mapper.Map<RoomCategoryDto>(rc)) ?? new List<RoomCategoryDto>();
    }

    public async Task<IEnumerable<RoomDto>> GetRoomsAsync(int hotelId)
    {
        var rooms = await _roomRepository.GetRoomsByHotelAsync(hotelId);
        return rooms.Select(r => _mapper.Map<RoomDto>(r));
    }

    public async Task<IEnumerable<AvailableRoomDto>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut)
    {
        var rooms = await _roomRepository.GetRoomsByHotelAsync(hotelId);
        var availableRooms = new List<AvailableRoomDto>();

        foreach (var room in rooms)
        {
            bool isOverlapping = await _bookingRepository.HasOverlappingBookingsAsync(room.Id, checkIn, checkOut);
            if (!isOverlapping && room.Status == RoomStatus.Available)
            {
                var dto = _mapper.Map<AvailableRoomDto>(room);
                dto.FinalPricePerNight = room.RoomCategory.BasePricePerNight ?? 0;
                availableRooms.Add(dto);
            }
        }

        return availableRooms;
    }

    public async Task<IEnumerable<AmenityDto>> GetHotelAmenitiesAsync(int hotelId)
    {
        var hotel = await _hotelRepository.GetHotelWithDetailsAsync(hotelId);
        return hotel?.HotelAmenities.Select(ha => _mapper.Map<AmenityDto>(ha.Amenity)) ?? new List<AmenityDto>();
    }
}

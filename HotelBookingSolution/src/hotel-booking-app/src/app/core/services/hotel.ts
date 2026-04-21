import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface HotelListDto {
  id: number;
  name: string;
  city?: string;
  country?: string;
  starRating?: number;
  hotelCode?: string;
  startingPrice?: number;
  isFullyBooked: boolean;
  amenities: AmenityDto[];
}

export interface HotelDetailDto extends HotelListDto {
  description?: string;
  state?: string;
  addressLine1?: string;
  checkInTime?: string;
  checkOutTime?: string;
  roomCategories: RoomCategoryDto[];
}

export interface RoomCategoryDto {
  id: number;
  name: string;
  description?: string;
  maxAdults?: number;
  maxChildren?: number;
  basePricePerNight?: number;
  capacity?: number;
}

export interface AmenityDto {
  id: number;
  name: string;
  type?: string;
}

export interface AvailableRoomDto {
  id: number;
  hotelId: number;
  roomCategoryId: number;
  roomNumber?: string;
  floor?: number;
  status?: string;
  roomCategory?: RoomCategoryDto;
  finalPricePerNight: number;
  isAvailable: boolean;
}

export interface SearchParams {
  location?: string;
  checkIn?: string;
  checkOut?: string;
  minPrice?: number;
  maxPrice?: number;
  amenityIds?: number[];
  adults?: number;
  children?: number;
  minStarRating?: number;
  sortBy?: string;
}

@Injectable({ providedIn: 'root' })
export class HotelService {
  private http = inject(HttpClient);
  private baseUrl = 'http://localhost:5261/api';

  getAllHotels(): Observable<HotelListDto[]> {
    return this.http.get<HotelListDto[]>(`${this.baseUrl}/Hotels`);
  }

  getHotelById(id: number): Observable<HotelDetailDto> {
    return this.http.get<HotelDetailDto>(`${this.baseUrl}/Hotels/${id}`);
  }

  getHotelAmenities(id: number): Observable<AmenityDto[]> {
    return this.http.get<AmenityDto[]>(`${this.baseUrl}/Hotels/${id}/amenities`);
  }

  getAvailableRooms(hotelId: number, checkIn: string, checkOut: string): Observable<AvailableRoomDto[]> {
    const params = new HttpParams().set('checkIn', checkIn).set('checkOut', checkOut);
    return this.http.get<AvailableRoomDto[]>(`${this.baseUrl}/Hotels/${hotelId}/available-rooms`, { params });
  }

  searchHotels(searchParams: SearchParams): Observable<HotelListDto[]> {
    let params = new HttpParams();
    if (searchParams.location) params = params.set('location', searchParams.location);
    if (searchParams.checkIn)  params = params.set('checkIn', searchParams.checkIn);
    if (searchParams.checkOut) params = params.set('checkOut', searchParams.checkOut);
    if (searchParams.minPrice != null) params = params.set('minPrice', searchParams.minPrice.toString());
    if (searchParams.maxPrice != null) params = params.set('maxPrice', searchParams.maxPrice.toString());
    if (searchParams.adults != null)   params = params.set('adults', searchParams.adults.toString());
    if (searchParams.children != null) params = params.set('children', searchParams.children.toString());
    if (searchParams.minStarRating != null) params = params.set('minStarRating', searchParams.minStarRating.toString());
    if (searchParams.sortBy)  params = params.set('sortBy', searchParams.sortBy);
    if (searchParams.amenityIds && searchParams.amenityIds.length > 0) {
      searchParams.amenityIds.forEach(id => {
        params = params.append('amenityIds', id.toString());
      });
    }
    return this.http.get<HotelListDto[]>(`${this.baseUrl}/Search/hotels`, { params });
  }

  getAllAmenities(): Observable<AmenityDto[]> {
    return this.http.get<AmenityDto[]>(`${this.baseUrl}/Admin/amenities`);
  }
}

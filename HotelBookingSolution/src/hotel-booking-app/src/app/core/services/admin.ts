import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AdminStats {
  totalBookings: number;
  activeHotels: number;
  totalUsers: number;
  totalRevenue: number;
  bookingsByStatus: { confirmed: number; pending: number; cancelled: number; completed: number };
  monthlyGrowth: number;
}

export interface AdminBooking {
  id: number;
  bookingReference?: string;
  guestName: string;
  guestEmail: string;
  hotelName: string;
  hotelCity?: string;
  roomName?: string;
  checkInDate?: string;
  checkOutDate?: string;
  adults?: number;
  children?: number;
  bookingStatus?: string;
  finalAmount?: number;
  conciergeFee: number;
  currency: string;
  createdAt: string;
}

export interface AdminUser {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  role: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http = inject(HttpClient);
  private baseUrl = 'http://localhost:5261/api/Admin';

  getStats(): Observable<AdminStats> {
    return this.http.get<AdminStats>(`${this.baseUrl}/stats`);
  }

  getBookings(page = 1, pageSize = 20, status?: string, search?: string): Observable<{ total: number; page: number; pageSize: number; bookings: AdminBooking[] }> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (status) params = params.set('status', status);
    if (search) params = params.set('search', search);
    return this.http.get<any>(`${this.baseUrl}/bookings`, { params });
  }

  updateBookingStatus(id: number, status: string): Observable<any> {
    return this.http.patch(`${this.baseUrl}/bookings/${id}/status`, { status });
  }

  getHotels(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/hotels`);
  }

  toggleHotelActive(id: number): Observable<any> {
    return this.http.patch(`${this.baseUrl}/hotels/${id}/toggle`, {});
  }

  getUsers(page = 1, pageSize = 20): Observable<{ total: number; users: AdminUser[] }> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<any>(`${this.baseUrl}/users`, { params });
  }
}

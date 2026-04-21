import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

export interface UserProfile {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  message: string;
  user: UserProfile;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5261/api/Auth';
  
  private currentUserSubject = new BehaviorSubject<UserProfile | null>(this.getSavedUser());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor() {}

  public get currentUserValue(): UserProfile | null {
    return this.currentUserSubject.value;
  }

  public get isLoggedIn(): boolean {
    return !!this.getToken();
  }

  public get isAdmin(): boolean {
    return this.currentUserValue?.role === 'Admin';
  }
  
  public getToken(): string | null {
    if (typeof window !== 'undefined') {
       return localStorage.getItem('hotel_token');
    }
    return null;
  }

  private getSavedUser(): UserProfile | null {
    if (typeof window !== 'undefined') {
      const saved = localStorage.getItem('hotel_user');
      return saved ? JSON.parse(saved) : null;
    }
    return null;
  }

  login(credentials: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials)
      .pipe(tap(res => {
        if (typeof window !== 'undefined' && res.token) {
          localStorage.setItem('hotel_token', res.token);
          localStorage.setItem('hotel_user', JSON.stringify(res.user));
          this.currentUserSubject.next(res.user);
        }
      }));
  }

  register(userData: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, userData)
      .pipe(tap(res => {
        if (typeof window !== 'undefined' && res.token) {
          localStorage.setItem('hotel_token', res.token);
          localStorage.setItem('hotel_user', JSON.stringify(res.user));
          this.currentUserSubject.next(res.user);
        }
      }));
  }

  logout() {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('hotel_token');
      localStorage.removeItem('hotel_user');
      this.currentUserSubject.next(null);
    }
  }
}

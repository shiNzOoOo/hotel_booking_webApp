import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

export interface AuthResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5261/api/Auth';
  
  private currentUserSubject = new BehaviorSubject<string | null>(this.getToken());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor() {}

  public get currentUserValue(): string | null {
    return this.currentUserSubject.value;
  }
  
  public getToken(): string | null {
    if (typeof window !== 'undefined') {
       return localStorage.getItem('hotel_token');
    }
    return null;
  }

  login(credentials: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials)
      .pipe(tap(res => {
        if (typeof window !== 'undefined' && res.token) {
          localStorage.setItem('hotel_token', res.token);
          this.currentUserSubject.next(res.token);
        }
      }));
  }

  register(userData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userData);
  }

  logout() {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('hotel_token');
      this.currentUserSubject.next(null);
    }
  }
}

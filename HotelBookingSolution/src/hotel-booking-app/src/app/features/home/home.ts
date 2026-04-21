import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HotelService, HotelListDto } from '../../core/services/hotel';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class HomeComponent implements OnInit {
  private router = inject(Router);
  private hotelService = inject(HotelService);

  // Search bar state
  searchLocation = '';
  checkIn = '';
  checkOut = '';
  guests = 2;

  // Featured hotels from API
  featuredHotels: HotelListDto[] = [];
  isLoadingHotels = true;

  ngOnInit() {
    // Set default check-in/out to next week
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 7);
    const nextWeek = new Date();
    nextWeek.setDate(nextWeek.getDate() + 14);
    this.checkIn = tomorrow.toISOString().split('T')[0];
    this.checkOut = nextWeek.toISOString().split('T')[0];

    // Load featured hotels
    this.hotelService.getAllHotels().subscribe({
      next: (hotels) => {
        this.featuredHotels = hotels.slice(0, 3);
        this.isLoadingHotels = false;
      },
      error: () => {
        this.isLoadingHotels = false;
      }
    });
  }

  search() {
    const params: any = {};
    if (this.searchLocation) params['location'] = this.searchLocation;
    if (this.checkIn) params['checkIn'] = this.checkIn;
    if (this.checkOut) params['checkOut'] = this.checkOut;
    if (this.guests) params['adults'] = this.guests;
    this.router.navigate(['/search'], { queryParams: params });
  }

  getStars(rating: number): number[] {
    return Array(Math.floor(rating)).fill(0);
  }

  getHotelImage(index: number): string {
    const images = [
      'https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?w=800&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1582719508461-905c673771fd?w=800&auto=format&fit=crop',
    ];
    return images[index % images.length];
  }
}

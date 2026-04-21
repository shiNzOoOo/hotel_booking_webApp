import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HotelService, HotelListDto, AmenityDto } from '../../core/services/hotel';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './search.html',
})
export class SearchComponent implements OnInit {
  private hotelService = inject(HotelService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  // Search params
  location = '';
  checkIn = '';
  checkOut = '';
  guests = 2;

  // Filter state
  minPrice: number | null = null;
  maxPrice: number | null = null;
  minStarRating: number | null = null;
  selectedAmenities: number[] = [];
  sortBy = 'rating_desc';

  // Data
  hotels: HotelListDto[] = [];
  allAmenities: AmenityDto[] = [];
  amenityGroups: { type: string; items: AmenityDto[] }[] = [];
  isLoading = true;
  hasError = false;

  // Collapsible filter sections
  showPriceFilter = true;
  showStarFilter = true;
  showAmenityFilter = true;

  ngOnInit() {
    // Default dates
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 7);
    const nextWeek = new Date();
    nextWeek.setDate(nextWeek.getDate() + 14);
    this.checkIn = tomorrow.toISOString().split('T')[0];
    this.checkOut = nextWeek.toISOString().split('T')[0];

    // Read query params if navigated from home
    this.route.queryParams.subscribe(params => {
      if (params['location']) this.location = params['location'];
      if (params['checkIn'])  this.checkIn  = params['checkIn'];
      if (params['checkOut']) this.checkOut = params['checkOut'];
      if (params['adults'])   this.guests   = +params['adults'];
    });

    // Load amenity list for sidebar
    this.hotelService.getAllAmenities().subscribe({
      next: (amenities) => {
        this.allAmenities = amenities;
        // Group by type
        const grouped: Record<string, AmenityDto[]> = {};
        amenities.forEach(a => {
          const t = a.type || 'Other';
          if (!grouped[t]) grouped[t] = [];
          grouped[t].push(a);
        });
        this.amenityGroups = Object.entries(grouped).map(([type, items]) => ({ type, items }));
      }
    });

    this.loadHotels();
  }

  loadHotels() {
    this.isLoading = true;
    this.hasError = false;

    const searchParams: any = {};
    if (this.location) searchParams.location = this.location;
    if (this.checkIn)  searchParams.checkIn = this.checkIn;
    if (this.checkOut) searchParams.checkOut = this.checkOut;
    if (this.guests)   searchParams.adults = this.guests;
    if (this.minPrice != null) searchParams.minPrice = this.minPrice;
    if (this.maxPrice != null) searchParams.maxPrice = this.maxPrice;
    if (this.minStarRating != null) searchParams.minStarRating = this.minStarRating;
    if (this.selectedAmenities.length > 0) searchParams.amenityIds = this.selectedAmenities;
    searchParams.sortBy = this.sortBy;

    this.hotelService.searchHotels(searchParams).subscribe({
      next: (hotels) => {
        this.hotels = hotels;
        this.isLoading = false;
      },
      error: () => {
        this.hasError = true;
        this.isLoading = false;
      }
    });
  }

  applyFilters() {
    this.loadHotels();
  }

  clearFilters() {
    this.minPrice = null;
    this.maxPrice = null;
    this.minStarRating = null;
    this.selectedAmenities = [];
    this.sortBy = 'rating_desc';
    this.loadHotels();
  }

  toggleAmenity(id: number) {
    const idx = this.selectedAmenities.indexOf(id);
    if (idx > -1) this.selectedAmenities.splice(idx, 1);
    else this.selectedAmenities.push(id);
  }

  isAmenitySelected(id: number): boolean {
    return this.selectedAmenities.includes(id);
  }

  setStarFilter(stars: number) {
    this.minStarRating = this.minStarRating === stars ? null : stars;
  }

  getHotelImage(index: number): string {
    const images = [
      'https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?w=600&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600&auto=format&fit=crop',
      'https://images.unsplash.com/photo-1582719508461-905c673771fd?w=600&auto=format&fit=crop',
    ];
    return images[index % images.length];
  }
}

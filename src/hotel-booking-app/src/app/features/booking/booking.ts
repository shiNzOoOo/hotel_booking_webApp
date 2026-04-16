import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-booking',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './booking.html',
})
export class BookingComponent {
  reservation = {
    hotel: 'The Azure Peninsula',
    location: 'Positano, Italy',
    checkIn: 'Oct 12, 2024',
    checkOut: 'Oct 18, 2024',
    guests: 2,
    roomType: 'Oceanview Suite',
    pricePerNight: 1250,
    nights: 6,
    taxes: 840,
    total: 8340
  };

  isProcessing = false;
  isConfirmed = false;

  confirmBooking() {
    this.isProcessing = true;
    setTimeout(() => {
      this.isProcessing = false;
      this.isConfirmed = true;
    }, 2000);
  }
}

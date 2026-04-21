import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-booking',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './booking.html',
  styleUrl: './booking.css',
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

  guest = {
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    specialRequests: ''
  };

  payment = {
    cardNumber: '',
    cardHolder: '',
    expiry: '',
    cvv: ''
  };

  isProcessing = false;
  isConfirmed = false;
  formError = '';

  get maskedCard(): string {
    const digits = this.payment.cardNumber.replace(/\D/g, '');
    return digits.length >= 4 ? `•••• •••• •••• ${digits.slice(-4)}` : '•••• •••• •••• ••••';
  }

  formatCardNumber(event: Event): void {
    const input = event.target as HTMLInputElement;
    let value = input.value.replace(/\D/g, '').substring(0, 16);
    value = value.replace(/(.{4})/g, '$1 ').trim();
    this.payment.cardNumber = value;
    input.value = value;
  }

  formatExpiry(event: Event): void {
    const input = event.target as HTMLInputElement;
    let value = input.value.replace(/\D/g, '').substring(0, 4);
    if (value.length >= 3) {
      value = value.substring(0, 2) + '/' + value.substring(2);
    }
    this.payment.expiry = value;
    input.value = value;
  }

  confirmBooking(): void {
    this.formError = '';

    if (!this.guest.firstName || !this.guest.lastName || !this.guest.email) {
      this.formError = 'Please fill in all required guest details.';
      return;
    }
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.guest.email)) {
      this.formError = 'Please enter a valid email address.';
      return;
    }

    const cardDigits = this.payment.cardNumber.replace(/\D/g, '');
    if (cardDigits.length < 16) {
      this.formError = 'Please enter a valid 16-digit card number.';
      return;
    }
    if (!this.payment.cardHolder) {
      this.formError = 'Please enter the name on your card.';
      return;
    }
    if (!this.payment.expiry || this.payment.expiry.length < 5) {
      this.formError = 'Please enter a valid expiry date (MM/YY).';
      return;
    }
    if (!this.payment.cvv || this.payment.cvv.length < 3) {
      this.formError = 'Please enter a valid CVV.';
      return;
    }

    this.isProcessing = true;
    setTimeout(() => {
      this.isProcessing = false;
      this.isConfirmed = true;
    }, 2500);
  }
}

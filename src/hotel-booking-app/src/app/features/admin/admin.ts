import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin.html',
})
export class AdminComponent {
  recentBookings = [
    { id: 'AZR-8492X', guest: 'Jane Doe', hotel: 'The Azure Peninsula', dates: 'Oct 12 - Oct 18', status: 'Confirmed', amount: 8340 },
    { id: 'SVN-9912C', guest: 'John Smith', hotel: 'Savanna Silk Camp', dates: 'Nov 01 - Nov 05', status: 'Pending', amount: 6400 },
    { id: 'ALP-2034Z', guest: 'Alice Johnson', hotel: 'Alpine Zenith Lodge', dates: 'Dec 10 - Dec 15', status: 'Confirmed', amount: 14000 }
  ];
}

import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AdminService, AdminStats, AdminBooking, AdminUser } from '../../core/services/admin';

type AdminTab = 'overview' | 'bookings' | 'hotels' | 'users';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './admin.html',
  styleUrl: './admin.css'
})
export class AdminComponent implements OnInit {
  private adminService = inject(AdminService);

  activeTab = 'overview';

  // Stats
  stats: AdminStats | null = null;
  statsLoading = true;

  // Bookings
  bookings: AdminBooking[] = [];
  bookingsTotal = 0;
  bookingsPage = 1;
  bookingsPageSize = 10;
  bookingsLoading = true;
  bookingStatusFilter = '';
  bookingSearch = '';

  // Hotels
  hotels: any[] = [];
  hotelsLoading = true;

  // Users
  users: AdminUser[] = [];
  usersTotal = 0;
  usersLoading = true;

  // UI
  updatingBookingId: number | null = null;
  toastMessage = '';
  toastVisible = false;

  ngOnInit() {
    this.loadStats();
    this.loadBookings();
    this.loadHotels();
    this.loadUsers();
  }

  setTab(tab: AdminTab) {
    this.activeTab = tab;
  }

  loadStats() {
    this.statsLoading = true;
    this.adminService.getStats().subscribe({
      next: (s) => { this.stats = s; this.statsLoading = false; },
      error: () => { this.statsLoading = false; }
    });
  }

  loadBookings() {
    this.bookingsLoading = true;
    this.adminService.getBookings(this.bookingsPage, this.bookingsPageSize, this.bookingStatusFilter || undefined, this.bookingSearch || undefined).subscribe({
      next: (res) => {
        this.bookings = res.bookings;
        this.bookingsTotal = res.total;
        this.bookingsLoading = false;
      },
      error: () => { this.bookingsLoading = false; }
    });
  }

  loadHotels() {
    this.hotelsLoading = true;
    this.adminService.getHotels().subscribe({
      next: (h) => { this.hotels = h; this.hotelsLoading = false; },
      error: () => { this.hotelsLoading = false; }
    });
  }

  loadUsers() {
    this.usersLoading = true;
    this.adminService.getUsers().subscribe({
      next: (res) => { this.users = res.users; this.usersTotal = res.total; this.usersLoading = false; },
      error: () => { this.usersLoading = false; }
    });
  }

  updateStatus(bookingId: number, status: string) {
    this.updatingBookingId = bookingId;
    this.adminService.updateBookingStatus(bookingId, status).subscribe({
      next: () => {
        const b = this.bookings.find(b => b.id === bookingId);
        if (b) b.bookingStatus = status;
        this.updatingBookingId = null;
        this.showToast(`Booking status updated to ${status}`);
      },
      error: () => {
        this.updatingBookingId = null;
        this.showToast('Failed to update status');
      }
    });
  }

  toggleHotel(id: number) {
    this.adminService.toggleHotelActive(id).subscribe({
      next: (res: any) => {
        const h = this.hotels.find(h => h.id === id);
        if (h) h.isActive = res.isActive;
        this.showToast(`Hotel ${res.isActive ? 'activated' : 'deactivated'}`);
      }
    });
  }

  addHotel() {
    this.showToast('Adding complex property listings is disabled in this environment.');
  }

  filterBookings() {
    this.bookingsPage = 1;
    this.loadBookings();
  }

  changePage(delta: number) {
    this.bookingsPage += delta;
    this.loadBookings();
  }

  get totalPages(): number {
    return Math.ceil(this.bookingsTotal / this.bookingsPageSize);
  }

  showToast(msg: string) {
    this.toastMessage = msg;
    this.toastVisible = true;
    setTimeout(() => { this.toastVisible = false; }, 3000);
  }

  statusClass(status?: string): string {
    switch (status?.toLowerCase()) {
      case 'confirmed':  return 'bg-green-100 text-green-700 border-green-200';
      case 'pending':    return 'bg-amber-100 text-amber-700 border-amber-200';
      case 'cancelled':  return 'bg-red-100 text-red-700 border-red-200';
      case 'completed':  return 'bg-blue-100 text-blue-700 border-blue-200';
      default:           return 'bg-slate-100 text-slate-700 border-slate-200';
    }
  }

  formatCurrency(amount?: number): string {
    if (amount == null) return '-';
    return '$' + amount.toLocaleString('en-US', { minimumFractionDigits: 0 });
  }

  formatDate(d?: string): string {
    if (!d) return '-';
    return new Date(d).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
  }
}

import { Routes } from '@angular/router';

import { HomeComponent } from './features/home/home';
import { LoginComponent } from './features/auth/login/login';
import { RegisterComponent } from './features/auth/register/register';
import { SearchComponent } from './features/search/search';
import { BookingComponent } from './features/booking/booking';
import { AdminComponent } from './features/admin/admin';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    { path: 'search', component: SearchComponent },
    { path: 'booking', component: BookingComponent },
    { path: 'payment', component: BookingComponent },
    { path: 'admin', component: AdminComponent },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: '**', redirectTo: '' }
];

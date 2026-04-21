import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './search.html',
})
export class SearchComponent {
  hotels = [
    {
      id: 1,
      name: 'The Azure Peninsula',
      rating: 4.9,
      location: 'Positano, Italy',
      price: 1250,
      image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuARXtseMJw4_TNhT__J4bUMr9fylaugFC836cNGMRR-1n550YN8lUh1IArKiomsNU5fKxW-EkE9lJUbg4miU6Ds6PcMfLx7LIIV-92hSp7T84w3-QLCbZeQVyg2bmuZVA8G8CNoiQDMV-dgYrm0Op04A3lKq35Tr59htxIFP16SK7otOekUMsbs6U0wwStEQBhjTGtZ3MHtKRa1KSyjhYnDpJfZQJqiwIF66F5bWPXkTNTDO5XluJ8P3Ga4_jOzDWBg-hp2jlTBkeHh',
      amenities: ['Private Beach', 'Spa', 'Michelin Star Dining'],
      availableRooms: 3
    },
    {
      id: 2,
      name: 'Alpine Zenith Lodge',
      rating: 5.0,
      location: 'Swiss Alps',
      price: 2800,
      image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuDLm52rwfHp7jPVysRQwZZaPwHRmus5uc5PBIstxIZM7PemSKRVl1q-Xn6pmVrJ5b9vuwjIwMdYRJ0eyKsEL-ovoonU3DAwlX8IfgitfjQhwwAkC7p99NxpBjpCo9mcJSZeVc1JBdgCkzeibmtSjjgIKtPclDh39b7L8VAHOt4L1nJ9PP75cDunqqXtZAKxl-evD-ZF-tIOpYgciB8wkRWYlV5qPLWeyl_oNpd6wxDGP_x3uMpd7cyAp3wXX8PKImVd2NzqaEoIJYEr',
      amenities: ['Ski-in/Ski-out', 'Helipad', 'Private Chef'],
      availableRooms: 1
    },
    {
      id: 3,
      name: 'Savanna Silk Camp',
      rating: 4.8,
      location: 'Serengeti, Tanzania',
      price: 1600,
      image: 'https://lh3.googleusercontent.com/aida-public/AB6AXuAZjHDbsSsQnC59JM_02cEj0r3fW5H6NEb8zCxP8InmNHWMMnkm0wOCkTV5OV9-1zgAXLNsEDZAzYvAIZnvDdMMpPZjdOI44R75ebvv9yKyr8tSad7bzEOzP3WAspB3vVYBXGVHT7t_ehi6qdJa0OqjSqUXrCHPyibs-8aS6Ak3ZxoNtS5K7583sg4n0Tc1cSsM0A83j9370fWwbqemzQh-Yqg3h9jsQQiuQSR1sqmQayDfHKdN1BYV1deIXtJ8uCOKlbRFl5LTxRHs',
      amenities: ['Safari Tours', 'Outdoor Shower', 'Infinity Pool'],
      availableRooms: 5
    }
  ];
}

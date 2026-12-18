
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Movie } from '../../models/movie.model';
import { MovieCard } from '../movie-card/movie-card';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, FormsModule, MovieCard],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  movies: Movie[] = [

    {
      id: 1,
      name: 'RRR',
      poster: 'https://i.pinimg.com/474x/64/07/ec/6407ecd88dfee7367c2cc080223ef107.jpg',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'A fictional story about two legendary revolutionaries fighting against British rule in India.',
      releaseDate: new Date('2022-03-25'),
      duration: 187,
      ticketPrice: 250,
      discount: 10,
      rating: 8.8,
      availableSeats: 45,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 2,
      name: 'Kalki 2898 AD',
      poster: 'https://m.media-amazon.com/images/M/MV5BMGRjZTQ0YzUtYWJjMS00OGY1LTkwNjMtYjYwZmFmNTY3MGZkXkEyXkFqcGc@._V1_.jpg',
      language: 'Telugu',
      genre: 'Sci-Fi',
      description: 'A futuristic science fiction adventure inspired by Indian mythology.',
      releaseDate: new Date('2024-06-27'),
      duration: 181,
      ticketPrice: 300,
      discount: 20,
      rating: 8.5,
      availableSeats: 30,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 3,
      name: 'Pushpa 2',
      poster: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQqeYCzxDipAPod-5-gYmx1e9eke2hzGGad5E8rC1c0rA&s=10',
      language: 'Telugu',
      genre: 'Action',
      description: 'The continuation of Pushpa Raj and his journey through the world of red sandalwood smuggling.',
      releaseDate: new Date('2024-12-05'),
      duration: 200,
      ticketPrice: 280,
      discount: 15,
      rating: 7.8,
      availableSeats: 0,
      totalSeats: 100,
      status: 'Housefull'
    },

    {
      id: 4,
      name: 'Devara',
      poster: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTisT7q1Mz65FWAmZu-4m0X8pU2eSDWffCFkZpa0d29ZA&s=10',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'An action drama set around a coastal village and its mysterious events.',
      releaseDate: new Date('2024-09-27'),
      duration: 175,
      ticketPrice: 250,
      discount: 10,
      rating: 7.2,
      availableSeats: 60,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 5,
      name: 'Salaar',
      poster: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSKGd9zkPNMj7yenfMmZ001HG3oM5DqXW6TDu-_hcnkEw&s=10',
      language: 'Telugu',
      genre: 'Action',
      description: 'An intense action drama about friendship, power and a kingdom.',
      releaseDate: new Date('2023-12-22'),
      duration: 175,
      ticketPrice: 270,
      discount: 5,
      rating: 6.8,
      availableSeats: 25,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 6,
      name: 'Game Changer',
      poster: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT3SPSkcxGoTjI-kTL8JHSQMrD7LZTc3pEoPjFWPeklNQ&s=10',
      language: 'Telugu',
      genre: 'Political Action',
      description: 'A political action drama about an honest officer fighting corruption.',
      releaseDate: new Date('2027-01-15'),
      duration: 165,
      ticketPrice: 300,
      discount: 0,
      rating: 8.2,
      availableSeats: 100,
      totalSeats: 100,
      status: 'Coming Soon'
    },

    {
      id: 7,
      name: 'Jersey',
      poster: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRSwoEjXMJwrEkCplleFrzJ99uTNUxdoWZYVh90Fwh66Q&s=10',
      language: 'Telugu',
      genre: 'Sports Drama',
      description: 'An emotional story about a talented cricketer who attempts to make a comeback.',
      releaseDate: new Date('2019-04-19'),
      duration: 157,
      ticketPrice: 220,
      discount: 10,
      rating: 8.6,
      availableSeats: 50,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 8,
      name: 'Avengers Endgame',
      poster: 'https://closeup.de/cdn/shop/files/G875725_9ed4b63c-fc1e-4b7b-b605-b45acc732870.jpg?v=1750237260&width=2048',
      language: 'English',
      genre: 'Superhero Action',
      description: 'The Avengers assemble for their final battle to restore the universe.',
      releaseDate: new Date('2019-04-26'),
      duration: 181,
      ticketPrice: 350,
      discount: 25,
      rating: 8.4,
      availableSeats: 100,
      totalSeats: 100,
      status: 'Coming Soon'
    }

  ];

  selectedLanguage = 'All';
  selectedStatus = 'All';
  selectedTiming = '10:00 AM';

  bookingMessage = '';

  selectedMovie: Movie | null = null;

  showTimings: string[] = [
    '10:00 AM',
    '01:30 PM',
    '04:30 PM',
    '07:30 PM',
    '10:00 PM'
  ];

  get languages(): string[] {

    return [
      'All',
      ...new Set(this.movies.map(m => m.language))
    ];

  }

  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;

    });

  }

  bookTicket(movieId: number): void {

    const movie = this.movies.find(m => m.id === movieId);

    if (!movie) {
      return;
    }

    if (
      movie.status !== 'Now Showing' ||
      movie.availableSeats <= 0
    ) {
      return;
    }

    movie.availableSeats--;

    this.selectedMovie = movie;

    if (movie.availableSeats === 0) {
      movie.status = 'Housefull';
    }

    this.bookingMessage =
      `Ticket booked successfully for ${movie.name} at ${this.selectedTiming}!`;

  }

  resetFilters(): void {

    this.selectedLanguage = 'All';
    this.selectedStatus = 'All';
    this.selectedTiming = '10:00 AM';

  }

}

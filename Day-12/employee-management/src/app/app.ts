import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';

import { Header } from './components/header/header';
import { Footer } from './components/footer/footer';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, Header, Footer],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  isPublicPage = true;

  constructor(private router: Router) {

    this.checkPublicPage();

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.checkPublicPage();
      });

  }

  checkPublicPage() {
    const currentUrl = this.router.url;

    this.isPublicPage =
      currentUrl === '/login' ||
      currentUrl === '/welcome';
  }

}
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {

  constructor(
    public auth: Auth,
    private router: Router
  ) {}

  get currentUser() {
    return this.auth.getUser();
  }

  get isAdmin() {
    return this.auth.getRole() === 'ADMIN';
  }

  get isEmployee() {
    return this.auth.getRole() === 'EMPLOYEE';
  }

  logout() {
    this.auth.logout();
  }
}
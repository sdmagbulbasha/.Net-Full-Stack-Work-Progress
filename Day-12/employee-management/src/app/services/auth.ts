
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  constructor(private router: Router) {}

  login(email: string, password: string): boolean {

    let role = '';

    if (email === 'admin@gmail.com' && password === 'Admin@123') {
      role = 'ADMIN';
    }
    else if (email === 'employee@gmail.com' && password === 'Employee@123') {
      role = 'EMPLOYEE';
    }

    if (role !== '') {

      const user = {
        email: email,
        role: role
      };

      localStorage.setItem('user', JSON.stringify(user));

      return true;
    }

    return false;
  }

  getUser() {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  getRole() {
    return this.getUser()?.role;
  }

  isLoggedIn(): boolean {
    return this.getUser() !== null;
  }

  logout() {
    localStorage.removeItem('user');
    this.router.navigate(['/login']);
  }
}


import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email = '';
  password = '';
  errorMessage = '';

  constructor(
    private auth: Auth,
    private router: Router
  ) {}

  login() {

    const success = this.auth.login(
      this.email,
      this.password
    );

    if (success) {

      if (this.auth.getRole() === 'ADMIN') {
        this.router.navigate(['/admin/dashboard']);
      }
      else {
        this.router.navigate(['/employee/dashboard']);
      }

    } else {
      this.errorMessage = 'Invalid Email or Password!';
    }

  }
}

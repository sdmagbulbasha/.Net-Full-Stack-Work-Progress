import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from './shared/header/header.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent],
  template: `
    <app-header></app-header>

    <main class="page-shell">
      <router-outlet></router-outlet>
    </main>

    <footer class="py-4 text-center muted small">
      CareerLaunch Job Application Portal · Practice project
    </footer>
  `
})
export class AppComponent {}
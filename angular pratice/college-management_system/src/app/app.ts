import { StudentForm } from './student-form/student-form';
import { Component } from '@angular/core';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [StudentForm],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {
}
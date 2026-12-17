import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { students } from '../student-data';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})

export class Home {

  students = students;

  totalStudents = students.length;

  totalBranches = new Set(
    students.map(s => s.department)
  ).size;

  finalYearStudents = students.filter(
    s => s.year === '4th Year'
  ).length;

  branches = [
    {
      code: 'CSE',
      name: 'Computer Science and Engineering',
      icon: '💻'
    },
    {
      code: 'ECE',
      name: 'Electronics and Communication Engineering',
      icon: '🔌'
    },
    {
      code: 'IT',
      name: 'Information Technology',
      icon: '🌐'
    }
  ];

  getStudentCount(department: string): number {
    return this.students.filter(
      s => s.department === department
    ).length;
  }

}

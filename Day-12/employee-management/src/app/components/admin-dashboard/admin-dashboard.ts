import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {

  get employees() {
    const savedEmployees = localStorage.getItem('employees');
    return savedEmployees ? JSON.parse(savedEmployees) : [];
  }

  get totalEmployees() {
    return this.employees.length;
  }

  get itEmployees() {
    return this.employees.filter(
      (employee: any) => employee.department.toLowerCase() === 'it'
    ).length;
  }

  get hrEmployees() {
    return this.employees.filter(
      (employee: any) => employee.department.toLowerCase() === 'hr'
    ).length;
  }

  get financeEmployees() {
    return this.employees.filter(
      (employee: any) => employee.department.toLowerCase() === 'finance'
    ).length;
  }

  get otherEmployees() {
    return this.employees.filter(
      (employee: any) =>
        !['it', 'hr', 'finance'].includes(employee.department.toLowerCase())
    ).length;
  }

  get departmentStats() {
    return [
      { name: 'IT', count: this.itEmployees, color: '#3157d5' },
      { name: 'HR', count: this.hrEmployees, color: '#16a36a' },
      { name: 'Finance', count: this.financeEmployees, color: '#f0a526' },
      { name: 'Other', count: this.otherEmployees, color: '#7c55c7' }
    ];
  }

  getPercentage(count: number) {
    return this.totalEmployees
      ? (count / this.totalEmployees) * 100
      : 0;
  }
}
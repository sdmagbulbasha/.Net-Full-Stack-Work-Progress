import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  employee: any = null;

  showTasks = true;

  tasks = [
    { id: 1, title: 'Complete Angular Training', status: 'Completed' },
    { id: 2, title: 'Develop Employee Management System', status: 'In Progress' },
    { id: 3, title: 'Submit Project Report', status: 'Pending' }
  ];

  constructor(private auth: Auth) {
    this.loadEmployee();
  }

  loadEmployee() {
    const currentUser = this.auth.getUser();

    const savedEmployees = localStorage.getItem('employees');

    const employees = savedEmployees
      ? JSON.parse(savedEmployees)
      : [];

    this.employee = employees.find(
      (emp: any) =>
        emp.email.toLowerCase() === currentUser?.email.toLowerCase()
    ) || null;
  }

  get completedTasks() {
    return this.tasks.filter(
      task => task.status === 'Completed'
    ).length;
  }

  get pendingTasks() {
    return this.tasks.filter(
      task => task.status === 'Pending'
    ).length;
  }

  get inProgressTasks() {
    return this.tasks.filter(
      task => task.status === 'In Progress'
    ).length;
  }

  get taskProgress() {
    return this.tasks.length
      ? (this.completedTasks / this.tasks.length) * 100
      : 0;
  }
}
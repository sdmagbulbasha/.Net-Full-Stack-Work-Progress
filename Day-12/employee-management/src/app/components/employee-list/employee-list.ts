import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {
  employees: any[] = [];
  searchText = '';
  sortBy = 'name';
  editingEmployeeId: number | null = null;

  errorMessage = '';
  successMessage = '';

  newEmployee = {
    name: '',
    email: '',
    department: ''
  };

  constructor() {
    const savedEmployees = localStorage.getItem('employees');

    if (savedEmployees) {
      this.employees = JSON.parse(savedEmployees);
    } else {
      this.employees = [
        { id: 1, name: 'Rahul', email: 'rahul@gmail.com', department: 'IT' },
        { id: 2, name: 'Priya', email: 'priya@gmail.com', department: 'HR' },
        { id: 3, name: 'Arun', email: 'arun@gmail.com', department: 'Finance' }
      ];

      this.saveEmployees();
    }
  }

  get filteredEmployees() {
    const search = this.searchText.toLowerCase().trim();

    return this.employees
      .filter(employee =>
        employee.name.toLowerCase().includes(search) ||
        employee.email.toLowerCase().includes(search) ||
        employee.department.toLowerCase().includes(search)
      )
      .sort((a, b) =>
        a[this.sortBy].localeCompare(b[this.sortBy])
      );
  }

  validateEmployee(): boolean {
    this.errorMessage = '';
    this.successMessage = '';

    if (
      !this.newEmployee.name.trim() ||
      !this.newEmployee.email.trim() ||
      !this.newEmployee.department.trim()
    ) {
      this.errorMessage = 'Please fill in all fields.';
      return false;
    }

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailPattern.test(this.newEmployee.email.trim())) {
      this.errorMessage = 'Please enter a valid email address.';
      return false;
    }

    const duplicateEmail = this.employees.some(employee =>
      employee.email.toLowerCase() ===
        this.newEmployee.email.trim().toLowerCase() &&
      employee.id !== this.editingEmployeeId
    );

    if (duplicateEmail) {
      this.errorMessage = 'This email address already exists.';
      return false;
    }

    return true;
  }

  addEmployee() {
    if (!this.validateEmployee()) {
      return;
    }

    const employee = {
      id: Date.now(),
      name: this.newEmployee.name.trim(),
      email: this.newEmployee.email.trim(),
      department: this.newEmployee.department.trim()
    };

    this.employees.push(employee);
    this.saveEmployees();

    this.resetForm();
    this.successMessage = 'Employee added successfully!';
  }

  editEmployee(employee: any) {
    this.errorMessage = '';
    this.successMessage = '';

    this.editingEmployeeId = employee.id;

    this.newEmployee = {
      name: employee.name,
      email: employee.email,
      department: employee.department
    };
  }

  updateEmployee() {
    if (!this.validateEmployee()) {
      return;
    }

    this.employees = this.employees.map(employee =>
      employee.id === this.editingEmployeeId
        ? {
            ...employee,
            name: this.newEmployee.name.trim(),
            email: this.newEmployee.email.trim(),
            department: this.newEmployee.department.trim()
          }
        : employee
    );

    this.saveEmployees();
    this.resetForm();

    this.successMessage = 'Employee updated successfully!';
  }

  deleteEmployee(id: number) {
    const confirmDelete = confirm(
      'Are you sure you want to delete this employee?'
    );

    if (confirmDelete) {
      this.employees = this.employees.filter(
        employee => employee.id !== id
      );

      this.saveEmployees();
      this.successMessage = 'Employee deleted successfully!';
      this.errorMessage = '';
    }
  }

  saveEmployees() {
    localStorage.setItem(
      'employees',
      JSON.stringify(this.employees)
    );
  }

  resetForm() {
    this.newEmployee = {
      name: '',
      email: '',
      department: ''
    };

    this.editingEmployeeId = null;
    this.errorMessage = '';
  }
}
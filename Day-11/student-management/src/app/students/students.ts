import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudentCard } from '../student-card/student-card';
import { students } from '../student-data';

@Component({
  selector: 'app-students',
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})

export class Students {

  students = students;

  filteredStudents = students;

  selectedDepartment = 'All';

  departments = ['All', 'CSE', 'ECE', 'IT'];

  totalStudents = students.length;

  cseStudents = students.filter(
    s => s.department === 'CSE'
  ).length;

  eceStudents = students.filter(
    s => s.department === 'ECE'
  ).length;

  itStudents = students.filter(
    s => s.department === 'IT'
  ).length;

  constructor(private route: ActivatedRoute) {

    this.route.queryParams.subscribe(params => {

      this.selectedDepartment =
        params['department'] || 'All';

      if (this.selectedDepartment === 'All') {

        this.filteredStudents = this.students;

      } else {

        this.filteredStudents = this.students.filter(
          s => s.department === this.selectedDepartment
        );

      }

    });

  }

}

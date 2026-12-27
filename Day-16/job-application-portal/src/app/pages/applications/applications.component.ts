import { Component, OnDestroy, computed, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { ApplicationService } from '../../services/application.service';
import { StoredApplication } from '../../models/application.model';

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [RouterLink, ReactiveFormsModule, CurrencyPipe, DatePipe],
  template: `
    <div class="container py-5">
      <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
          <span class="text-primary fw-bold small">YOUR WORKSPACE</span>
          <h1 class="fw-bold mt-2 mb-1">Applications</h1>
          <p class="muted mb-0">Review and manage the applications submitted in this session.</p>
        </div>
        <a routerLink="/apply" class="btn btn-primary rounded-pill px-4">+ New application</a>
      </div>

      <form [formGroup]="filterForm" class="card p-3 p-md-4 mb-4">
        <div class="row g-3">
          <div class="col-md-7">
            <label for="applicantSearch" class="form-label">Search applicant</label>
            <input id="applicantSearch" class="form-control" formControlName="search" placeholder="Search by applicant name">
          </div>
          <div class="col-md-5">
            <label for="roleFilter" class="form-label">Filter by job role</label>
            <select id="roleFilter" class="form-select" formControlName="role">
              <option value="">All job roles</option>
              @for (jobRole of roles(); track jobRole) {
                <option [value]="jobRole">{{ jobRole }}</option>
              }
            </select>
          </div>
        </div>
      </form>

      <div class="d-flex justify-content-between mb-3">
        <strong>{{ filtered().length }} application(s)</strong>
        <span class="badge text-bg-light">Session only</span>
      </div>

      @if (filtered().length) {
        <div class="row g-3">
          @for (application of filtered(); track application.id) {
            <div class="col-lg-6">
              <article class="card p-4 h-100">
                <div class="d-flex justify-content-between">
                  <div>
                    <span class="role-tag">{{ application.professionalInformation.jobRole }}</span>
                    <h2 class="h5 fw-bold mt-3 mb-1">{{ application.personalInformation.fullName }}</h2>
                    <p class="muted small">{{ application.personalInformation.email }}</p>
                  </div>
                  <div class="avatar">{{ initials(application.personalInformation.fullName) }}</div>
                </div>

                <div class="row g-3 mt-1 info-grid">
                  <div class="col-6">
                    <small>Qualification</small>
                    <strong>{{ application.educationalInformation.qualification }}</strong>
                  </div>
                  <div class="col-6">
                    <small>Experience</small>
                    <strong>{{ application.professionalInformation.experienceType === 'Fresher' ? 'Fresher' : application.professionalInformation.yearsOfExperience + ' years' }}</strong>
                  </div>
                  <div class="col-6">
                    <small>Expected salary</small>
                    <strong>{{ application.professionalInformation.expectedSalary | currency:'INR':'symbol':'1.0-0' }} / month</strong>
                  </div>
                  <div class="col-6">
                    <small>Technical skills</small>
                    <strong>{{ application.skills.length }} added</strong>
                  </div>
                </div>

                <div class="d-flex flex-wrap gap-2 mt-3">
                  @for (skill of application.skills.slice(0, 4); track skill.name) {
                    <span class="skill-chip">{{ skill.name }}</span>
                  }
                </div>

                <div class="d-flex justify-content-between align-items-center mt-4 pt-3 border-top">
                  <small class="muted">Submitted {{ application.submittedAt | date:'mediumDate' }}</small>
                  <div class="d-flex gap-2">
                    <a class="btn btn-sm btn-outline-primary rounded-pill" [routerLink]="['/applications', application.id]">View details</a>
                    <button type="button" class="btn btn-sm btn-outline-danger rounded-pill" (click)="remove(application.id)">Delete</button>
                  </div>
                </div>
              </article>
            </div>
          }
        </div>
      } @else {
        <div class="card text-center p-5 empty">
          <div class="empty-icon">⌕</div>
          <h2 class="h4 fw-bold mt-3">No Applications Found</h2>
          <p class="muted">{{ all().length ? 'Try changing your search or filter.' : 'Your submitted applications will appear here.' }}</p>
          @if (!all().length) {
            <a routerLink="/apply" class="btn btn-primary rounded-pill px-4 align-self-center">Create your first application</a>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .role-tag{display:inline-block;padding:6px 10px;border-radius:30px;background:#eff0ff;color:#4b5bd3;font-size:.72rem;font-weight:800}
    .avatar{width:48px;height:48px;border-radius:15px;display:grid;place-items:center;background:#e8f5ef;color:#16885e;font-weight:800}
    .info-grid small,.info-grid strong{display:block}
    .info-grid small{color:#8993a6;font-size:.75rem;margin-bottom:4px}
    .info-grid strong{font-size:.88rem}
    .skill-chip{padding:5px 10px;border-radius:30px;background:#f2f4f8;color:#58647a;font-size:.72rem}
    .empty{border-style:dashed}
    .empty-icon{margin:auto;width:58px;height:58px;display:grid;place-items:center;border-radius:18px;background:#eff0ff;color:#4b5bd3;font-size:2rem}
  `]
})
export class ApplicationsComponent implements OnDestroy {
  private readonly service = inject(ApplicationService);
  private readonly fb = inject(FormBuilder);
  private readonly filterSubscription: Subscription;

  readonly all = signal<StoredApplication[]>(this.service.getAllApplications());
  readonly filterForm = this.fb.nonNullable.group({ search: '', role: '' });

  readonly roles = computed(() =>
    [...new Set(this.all().map(item => item.professionalInformation.jobRole))].sort()
  );

  readonly filtered = computed(() => {
    const filters = this.filterForm.getRawValue();
    const search = filters.search.trim().toLowerCase();

    return this.all().filter(item =>
      item.personalInformation.fullName.toLowerCase().includes(search) &&
      (!filters.role || item.professionalInformation.jobRole === filters.role)
    );
  });

  constructor() {
    this.filterSubscription = this.filterForm.valueChanges.subscribe(() => {
      this.all.update(items => [...items]);
    });
  }

  ngOnDestroy(): void {
    this.filterSubscription.unsubscribe();
  }

  initials(name: string): string {
    return name.split(' ').filter(Boolean).slice(0, 2).map(part => part[0]).join('').toUpperCase();
  }

  remove(id: string): void {
    if (confirm('Delete this application?')) {
      this.service.deleteApplication(id);
      this.all.set(this.service.getAllApplications());
    }
  }
}

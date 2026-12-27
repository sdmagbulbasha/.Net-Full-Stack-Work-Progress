
import { Component, inject } from '@angular/core';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApplicationService } from '../../services/application.service';
import { StoredApplication } from '../../models/application.model';

@Component({
  selector: 'app-application-details',
  standalone: true,
  imports: [RouterLink, CurrencyPipe, DatePipe, DecimalPipe],
  template: `
    <div class="container py-5">
      @if (application; as a) {
        <a routerLink="/applications" class="back-link">← Back to applications</a>

        <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mt-4 mb-4">
          <div>
            <span class="text-primary fw-bold small">APPLICANT PROFILE</span>
            <h1 class="fw-bold mt-2 mb-1">{{ a.personalInformation.fullName }}</h1>
            <p class="muted mb-0">
              {{ a.professionalInformation.jobRole }} ·
              {{ a.professionalInformation.experienceType }}
            </p>
          </div>
          <span class="badge text-bg-success rounded-pill p-2">
            Submitted {{ a.submittedAt | date:'mediumDate' }}
          </span>
        </div>

        <div class="row g-4">
          <div class="col-lg-8">
            <section class="card p-4 mb-4">
              <h2 class="h5 fw-bold mb-4">Personal information</h2>
              <div class="row g-3">
                <div class="col-md-6">
                  <small>Email</small>
                  <strong>{{ a.personalInformation.email }}</strong>
                </div>
                <div class="col-md-6">
                  <small>Phone</small>
                  <strong>{{ a.personalInformation.phone }}</strong>
                </div>
                <div class="col-md-6">
                  <small>Date of birth</small>
                  <strong>{{ a.personalInformation.dateOfBirth | date:'longDate' }}</strong>
                </div>
                <div class="col-md-6">
                  <small>Gender</small>
                  <strong>{{ a.personalInformation.gender }}</strong>
                </div>
                <div class="col-md-6">
                  <small>City</small>
                  <strong>{{ a.personalInformation.city }}</strong>
                </div>
                <div class="col-md-6">
                  <small>PIN code</small>
                  <strong>{{ a.personalInformation.pinCode }}</strong>
                </div>
                <div class="col-12">
                  <small>Address</small>
                  <strong>{{ a.personalInformation.address }}</strong>
                </div>
              </div>
            </section>

            <section class="card p-4 mb-4">
              <h2 class="h5 fw-bold mb-4">Education</h2>
              <div class="row g-3">
                <div class="col-md-6">
                  <small>Qualification</small>
                  <strong>{{ a.educationalInformation.qualification }}</strong>
                </div>
                <div class="col-md-6">
                  <small>Specialization</small>
                  <strong>{{ a.educationalInformation.specialization }}</strong>
                </div>
                <div class="col-md-6">
                  <small>College</small>
                  <strong>{{ a.educationalInformation.collegeName }}</strong>
                </div>
                <div class="col-md-3">
                  <small>Graduation year</small>
                  <strong>{{ a.educationalInformation.graduationYear }}</strong>
                </div>
                <div class="col-md-3">
                  <small>Percentage</small>
                  <strong>{{ +a.educationalInformation.percentage | number:'1.0-2' }}%</strong>
                </div>
              </div>
            </section>

            <section class="card p-4 mb-4">
              <h2 class="h5 fw-bold mb-4">Professional information</h2>
              <div class="row g-3">
                <div class="col-md-6">
                  <small>Job role</small>
                  <strong>{{ a.professionalInformation.jobRole }}</strong>
                </div>
                <div class="col-md-6">
                  <small>Experience type</small>
                  <strong>{{ a.professionalInformation.experienceType }}</strong>
                </div>

                @if (a.professionalInformation.experienceType === 'Experienced') {
                  <div class="col-md-6">
                    <small>Years of experience</small>
                    <strong>{{ a.professionalInformation.yearsOfExperience }}</strong>
                  </div>
                  <div class="col-md-6">
                    <small>Previous company</small>
                    <strong>{{ a.professionalInformation.previousCompany }}</strong>
                  </div>
                  <div class="col-md-6">
                    <small>Notice period</small>
                    <strong>{{ a.professionalInformation.noticePeriod }}</strong>
                  </div>
                }

                <div class="col-md-6">
                  <small>Expected salary</small>
                  <strong>
                    {{ +a.professionalInformation.expectedSalary | currency:'INR':'symbol':'1.0-0' }}
                    / month
                  </strong>
                </div>
                <div class="col-md-6">
                  <small>Preferred location</small>
                  <strong>{{ a.professionalInformation.preferredLocation }}</strong>
                </div>
              </div>
            </section>

            <section class="card p-4 mb-4">
              <h2 class="h5 fw-bold mb-4">Projects</h2>

              @if (a.projects.length) {
                @for (p of a.projects; track p.title) {
                  <div class="project">
                    <h3 class="h6 fw-bold">{{ p.title }}</h3>
                    <p class="text-primary small">{{ p.technologies }}</p>
                    <p class="muted">{{ p.description }}</p>

                    @if (p.githubUrl) {
                      <a [href]="p.githubUrl" target="_blank" rel="noopener noreferrer">
                        Open GitHub repository ↗
                      </a>
                    }
                  </div>
                }
              } @else {
                <p class="muted mb-0">No project details provided.</p>
              }
            </section>
          </div>

          <div class="col-lg-4">
            <section class="card p-4">
              <h2 class="h5 fw-bold mb-3">Technical skills</h2>

              @for (s of a.skills; track s.name) {
                <div class="skill-line">
                  <div class="d-flex justify-content-between">
                    <strong>{{ s.name }}</strong>
                    <span>{{ s.proficiency }}</span>
                  </div>
                  <div class="skill-track">
                    <div
                      [style.width]="
                        s.proficiency === 'Advanced'
                          ? '100%'
                          : s.proficiency === 'Intermediate'
                            ? '65%'
                            : '30%'
                      ">
                    </div>
                  </div>
                </div>
              }
            </section>

            <section class="card p-4 mt-4">
              <h2 class="h5 fw-bold mb-3">Application reference</h2>
              <small>Reference ID</small>
              <strong class="reference">{{ a.id }}</strong>
              <small class="mt-3">Submitted on</small>
              <strong>{{ a.submittedAt | date:'medium' }}</strong>
            </section>
          </div>
        </div>
      } @else {
        <div class="card text-center p-5">
          <h1 class="h4 fw-bold">Application not found</h1>
          <p class="muted">
            This application may have been removed or the link is incorrect.
          </p>
          <a routerLink="/applications" class="btn btn-primary rounded-pill align-self-center">
            Back to applications
          </a>
        </div>
      }
    </div>
  `,
  styles: [`
    .back-link {
      color: #4b5bd3;
      font-weight: 700;
    }

    section small {
      display: block;
      color: #8993a6;
      font-size: .75rem;
      margin-bottom: 4px;
    }

    section strong {
      display: block;
      font-size: .9rem;
      overflow-wrap: anywhere;
    }

    .project + .project {
      border-top: 1px solid #edf0f5;
      padding-top: 18px;
      margin-top: 18px;
    }

    .project a {
      font-size: .85rem;
      font-weight: 600;
    }

    .skill-line {
      margin-bottom: 20px;
    }

    .skill-line span {
      color: #8792a6;
      font-size: .78rem;
    }

    .skill-track {
      height: 7px;
      background: #edf0f6;
      border-radius: 20px;
      margin-top: 9px;
    }

    .skill-track div {
      height: 100%;
      background: #5968e8;
      border-radius: 20px;
    }

    .reference {
      font-size: .78rem;
      color: #4b5bd3;
    }
  `]
})
export class ApplicationDetailsComponent {
  private route = inject(ActivatedRoute);
  private service = inject(ApplicationService);

  application: StoredApplication | undefined =
    this.service.getApplicationById(
      this.route.snapshot.paramMap.get('id') ?? ''
    );
}

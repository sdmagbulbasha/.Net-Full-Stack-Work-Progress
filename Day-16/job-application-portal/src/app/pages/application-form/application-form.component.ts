import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { AbstractControl, FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { ApplicationService } from '../../services/application.service';
import {
  emailDomainValidator,
  minimumAgeValidator,
  nameValidator,
  passwordMatchValidator,
  passwordStrengthValidator,
  uniqueSkillValidator,
  usernameValidator
} from '../../validators/custom-validators';

@Component({
  selector: 'app-application-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './application-form.component.html',
  styles: [`
    .form-wrap{max-width:1040px}
    .page-intro{padding:42px 0 28px}
    .page-intro h1{font-weight:800;letter-spacing:-1.5px}
    .form-section{margin-bottom:22px}
    .section-subtitle{font-size:.9rem;margin:4px 0 0}
    .step-pill{background:#f0f1ff;color:#4b5bd3;padding:7px 12px;border-radius:30px;font-size:.75rem;font-weight:800}
    .skill-project{border:1px solid #e8ebf3;border-radius:14px;padding:18px;background:#fafbfe;margin-bottom:12px}
    .form-actions{position:sticky;bottom:0;background:#f4f6fbeb;backdrop-filter:blur(10px);padding:16px 0;border-top:1px solid #e5e9f2;z-index:5}
    .password-rules{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:5px 14px;font-size:.78rem;color:#7b879b}
    .rule-ok{color:#16885e}
    @media(max-width:575px){.section-card{padding:1.1rem}.password-rules{grid-template-columns:1fr}}
  `]
})
export class ApplicationFormComponent implements OnInit, OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(ApplicationService);
  private experienceSubscription?: Subscription;
  private skillSubscriptions: Subscription[] = [];

  readonly currentYear = new Date().getFullYear();
  readonly qualifications = ['B.Tech', 'B.E', 'B.Sc', 'BCA', 'MCA', 'M.Tech', 'MBA'];
  readonly roles = ['Frontend Developer', 'Backend Developer', 'Full Stack Developer', 'Software Tester', 'Data Analyst', 'UI/UX Designer'];
  readonly locations = ['Hyderabad', 'Bengaluru', 'Chennai', 'Pune', 'Mumbai', 'Delhi', 'Remote'];
  readonly noticePeriods = ['Immediate', '15 Days', '30 Days', '60 Days', '90 Days'];

  successMessage = '';

  form = this.fb.group({
    personalInformation: this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(3), nameValidator()]],
      email: ['', [Validators.required, Validators.email, emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])]],
      phone: ['', [Validators.required, Validators.pattern(/^[0-9]{10}$/)]],
      dateOfBirth: ['', [Validators.required, minimumAgeValidator(18)]],
      gender: ['', Validators.required],
      address: ['', [Validators.required, Validators.minLength(10)]],
      city: ['', Validators.required],
      pinCode: ['', [Validators.required, Validators.pattern(/^[0-9]{6}$/)]]
    }),
    educationalInformation: this.fb.group({
      qualification: ['', Validators.required],
      specialization: ['', Validators.required],
      collegeName: ['', Validators.required],
      graduationYear: ['', [Validators.required, Validators.min(1950), Validators.max(this.currentYear)]],
      percentage: ['', [Validators.required, Validators.min(0), Validators.max(100)]]
    }),
    professionalInformation: this.fb.group({
      jobRole: ['', Validators.required],
      experienceType: ['Fresher', Validators.required],
      yearsOfExperience: [{ value: '', disabled: true }],
      previousCompany: [{ value: '', disabled: true }],
      expectedSalary: ['', [Validators.required, Validators.min(15000)]],
      preferredLocation: ['', Validators.required],
      noticePeriod: [{ value: '', disabled: true }]
    }),
    accountInformation: this.fb.group({
      username: ['', [Validators.required, Validators.minLength(5), usernameValidator()]],
      password: ['', [Validators.required, passwordStrengthValidator()]],
      confirmPassword: ['', Validators.required],
      terms: [false, Validators.requiredTrue]
    }, { validators: passwordMatchValidator() }),
    skills: this.fb.array([this.newSkill()]),
    projects: this.fb.array([])
  });

  ngOnInit(): void {
    this.experienceSubscription = this.professional.get('experienceType')?.valueChanges.subscribe(value => {
      this.configureExperience(value);
    });
    this.configureExperience('Fresher');
    this.watchSkillChanges();
  }

  ngOnDestroy(): void {
    this.experienceSubscription?.unsubscribe();
    this.clearSkillSubscriptions();
  }

  get personal(): FormGroup {
    return this.form.get('personalInformation') as FormGroup;
  }

  get education(): FormGroup {
    return this.form.get('educationalInformation') as FormGroup;
  }

  get professional(): FormGroup {
    return this.form.get('professionalInformation') as FormGroup;
  }

  get account(): FormGroup {
    return this.form.get('accountInformation') as FormGroup;
  }

  get skills(): FormArray {
    return this.form.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.form.get('projects') as FormArray;
  }

  get password(): AbstractControl | null {
    return this.account.get('password');
  }

  private newSkill(): FormGroup {
    return this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2), uniqueSkillValidator()]],
      proficiency: ['', Validators.required]
    });
  }

  private newProject(): FormGroup {
    return this.fb.group({
      title: ['', Validators.required],
      technologies: ['', Validators.required],
      description: ['', [Validators.required, Validators.minLength(20)]],
      githubUrl: ['', [Validators.pattern(/^https:\/\/(www\.)?github\.com\/[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+\/?$/)]]
    });
  }

  private watchSkillChanges(): void {
    this.clearSkillSubscriptions();
    this.skills.controls.forEach(control => {
      const nameControl = control.get('name');
      if (nameControl) {
        this.skillSubscriptions.push(nameControl.valueChanges.subscribe(() => {
          this.refreshSkillValidation();
        }));
      }
    });
    this.refreshSkillValidation();
  }

  private clearSkillSubscriptions(): void {
    this.skillSubscriptions.forEach(subscription => subscription.unsubscribe());
    this.skillSubscriptions = [];
  }

  refreshSkillValidation(): void {
    this.skills.controls.forEach(control => {
      control.get('name')?.updateValueAndValidity({ onlySelf: true, emitEvent: false });
    });
    this.skills.updateValueAndValidity({ emitEvent: false });
  }

  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.newSkill());
      this.watchSkillChanges();
    }
  }

  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
      this.watchSkillChanges();
    }
  }

  addProject(): void {
    this.projects.push(this.newProject());
  }

  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  private configureExperience(value: unknown): void {
    const years = this.professional.get('yearsOfExperience');
    const company = this.professional.get('previousCompany');
    const notice = this.professional.get('noticePeriod');

    if (value === 'Experienced') {
      years?.enable({ emitEvent: false });
      company?.enable({ emitEvent: false });
      notice?.enable({ emitEvent: false });
      years?.setValidators([Validators.required, Validators.min(0.1)]);
      company?.setValidators(Validators.required);
      notice?.setValidators(Validators.required);
    } else {
      years?.clearValidators();
      company?.clearValidators();
      notice?.clearValidators();
      years?.reset('', { emitEvent: false });
      company?.reset('', { emitEvent: false });
      notice?.reset('', { emitEvent: false });
      years?.disable({ emitEvent: false });
      company?.disable({ emitEvent: false });
      notice?.disable({ emitEvent: false });
    }

    years?.updateValueAndValidity({ emitEvent: false });
    company?.updateValueAndValidity({ emitEvent: false });
    notice?.updateValueAndValidity({ emitEvent: false });
  }

  invalid(group: FormGroup, key: string): boolean {
    const control = group.get(key);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  isValid(group: FormGroup, key: string): boolean {
    const control = group.get(key);
    return !!control && control.valid && (control.touched || control.dirty);
  }

  skillInvalid(index: number): boolean {
    const control = this.skills.at(index).get('name');
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  projectInvalid(index: number, key: string): boolean {
    const control = this.projects.at(index).get(key);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  passwordHasLength(): boolean {
    return String(this.password?.value ?? '').length >= 6;
  }

  passwordHasUpper(): boolean {
    return /[A-Z]/.test(String(this.password?.value ?? ''));
  }

  passwordHasLower(): boolean {
    return /[a-z]/.test(String(this.password?.value ?? ''));
  }

  passwordHasNumber(): boolean {
    return /[0-9]/.test(String(this.password?.value ?? ''));
  }

  passwordHasSpecial(): boolean {
    return /[^A-Za-z0-9]/.test(String(this.password?.value ?? ''));
  }

  passwordHasNoWhitespace(): boolean {
    return !/\s/.test(String(this.password?.value ?? ''));
  }

  loadSample(): void {
    this.form.patchValue({
      personalInformation: {
        fullName: 'Aarav Sharma',
        email: 'aarav.sharma@gmail.com',
        phone: '9876543210',
        dateOfBirth: '2000-05-14',
        gender: 'Male',
        address: '12 Lake View Road, Madhapur',
        city: 'Hyderabad',
        pinCode: '500081'
      },
      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Information Technology',
        collegeName: 'ABC Institute of Technology',
       graduationYear: String(this.currentYear - 1),
percentage: '82'
      },
      professionalInformation: {
        jobRole: 'Frontend Developer',
        experienceType: 'Fresher',
        expectedSalary: '30000',
        preferredLocation: 'Hyderabad'
      },
      accountInformation: {
        username: 'aarav_01',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        terms: true
      }
    });

    this.skills.clear();
    this.skills.push(this.newSkill());
    this.skills.at(0).patchValue({ name: 'Angular', proficiency: 'Intermediate' });
    this.projects.clear();
    this.watchSkillChanges();
    this.form.markAllAsTouched();
  }

  patchPersonalInfo(): void {
    this.personal.patchValue({ city: 'Bengaluru', pinCode: '560001' });
  }

  getRawValue() {
    return this.form.getRawValue();
  }

  submit(): void {
    this.form.markAllAsTouched();
    this.refreshSkillValidation();

    if (this.form.invalid) return;

    const raw = this.form.getRawValue();
    const { accountInformation, ...applicationData } = raw;
    void accountInformation;

    const saved = this.service.addApplication(applicationData as never);
    this.successMessage = `Application submitted successfully. Reference ID: ${saved.id}`;

    this.form.reset();
    this.skills.clear();
    this.skills.push(this.newSkill());
    this.projects.clear();
    this.professional.get('experienceType')?.setValue('Fresher');
    this.configureExperience('Fresher');
    this.watchSkillChanges();

    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  reset(): void {
    this.form.reset();
    this.skills.clear();
    this.skills.push(this.newSkill());
    this.projects.clear();
    this.professional.get('experienceType')?.setValue('Fresher');
    this.configureExperience('Fresher');
    this.watchSkillChanges();
    this.successMessage = '';
  }
}

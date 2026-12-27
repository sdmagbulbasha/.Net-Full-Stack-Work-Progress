export interface Skill {
  name: string;
  proficiency: string;
}

export interface Project {
  title: string;
  technologies: string;
  description: string;
  githubUrl: string;
}

export interface PersonalInformation {
  fullName: string;
  email: string;
  phone: string;
  dateOfBirth: string;
  gender: string;
  address: string;
  city: string;
  pinCode: string;
}

export interface EducationalInformation {
  qualification: string;
  specialization: string;
  collegeName: string;
  graduationYear: number | string;
  percentage: number | string;
}

export interface ProfessionalInformation {
  jobRole: string;
  experienceType: string;
  yearsOfExperience: number | string;
  previousCompany: string;
  expectedSalary: number | string;
  preferredLocation: string;
  noticePeriod: string;
}

export interface ApplicationData {
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  skills: Skill[];
  projects: Project[];
}

export interface StoredApplication extends ApplicationData {
  id: string;
  submittedAt: string;
}
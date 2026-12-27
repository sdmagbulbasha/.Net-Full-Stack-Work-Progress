import { AbstractControl, ValidatorFn } from '@angular/forms';

export function nameValidator(): ValidatorFn {
  return control => {
    const value = String(control.value ?? '').trim();
    return !value || /^[A-Za-z]+(?:[ '-][A-Za-z]+)*$/.test(value)
      ? null
      : { nameInvalid: true };
  };
}

export function emailDomainValidator(allowedDomains: string[]): ValidatorFn {
  const domains = allowedDomains.map(domain => domain.toLowerCase());
  return control => {
    const value = String(control.value ?? '').trim().toLowerCase();
    if (!value) return null;
    const domain = value.split('@').pop() ?? '';
    return domains.includes(domain) ? null : { emailDomain: true };
  };
}

export function passwordStrengthValidator(): ValidatorFn {
  return control => {
    const value = String(control.value ?? '');
    if (!value) return null;

    const errors: Record<string, boolean> = {};
    if (value.length < 6) errors['minLength'] = true;
    if (!/[A-Z]/.test(value)) errors['uppercase'] = true;
    if (!/[a-z]/.test(value)) errors['lowercase'] = true;
    if (!/[0-9]/.test(value)) errors['number'] = true;
    if (!/[^A-Za-z0-9]/.test(value)) errors['special'] = true;
    if (/\s/.test(value)) errors['whitespace'] = true;

    return Object.keys(errors).length ? { passwordStrength: errors } : null;
  };
}

export function passwordMatchValidator(): ValidatorFn {
  return control => {
    const password = control.get('password')?.value;
    const confirmation = control.get('confirmPassword')?.value;
    return !password || !confirmation || password === confirmation
      ? null
      : { passwordMismatch: true };
  };
}

export function minimumAgeValidator(minimumAge: number): ValidatorFn {
  return control => {
    const value = String(control.value ?? '');
    if (!value) return null;

    const birthDate = new Date(`${value}T00:00:00`);
    const today = new Date();

    if (Number.isNaN(birthDate.getTime())) return { invalidDate: true };
    if (birthDate > today) return { futureDate: true };

    let age = today.getFullYear() - birthDate.getFullYear();
    const beforeBirthday =
      today.getMonth() < birthDate.getMonth() ||
      (today.getMonth() === birthDate.getMonth() && today.getDate() < birthDate.getDate());

    if (beforeBirthday) age--;

    return age >= minimumAge ? null : { minimumAge: true };
  };
}

export function usernameValidator(): ValidatorFn {
  return control => {
    const value = String(control.value ?? '');
    return !value || /^[A-Za-z][A-Za-z0-9_]*$/.test(value)
      ? null
      : { usernameInvalid: true };
  };
}

export function uniqueSkillValidator(): ValidatorFn {
  return control => {
    const skillsArray = control.parent?.parent;
    const value = String(control.value ?? '').trim().toLowerCase();

    if (!skillsArray || !value || !Array.isArray(skillsArray.value)) return null;

    const matches = (skillsArray.value as Array<{ name?: string }>).filter(
      skill => String(skill.name ?? '').trim().toLowerCase() === value
    ).length;

    return matches > 1 ? { duplicateSkill: true } : null;
  };
}

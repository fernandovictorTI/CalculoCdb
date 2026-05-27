import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function monthsValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (control.value === null || control.value === undefined || control.value === '') {
      return null;
    }

    const value = Number(control.value);

    if (!Number.isInteger(value) || Number.isNaN(value)) {
      return { invalidMonths: true };
    }

    if (value <= 1) {
      return { minMonths: true };
    }

    return null;
  };
}

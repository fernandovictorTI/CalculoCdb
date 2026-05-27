import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function currencyValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (control.value === null || control.value === undefined || control.value === '') {
      return null;
    }

    let value: number;

    if (typeof control.value === 'number') {
      value = control.value;
    } else {
      const stringValue = String(control.value).trim();
      if (!stringValue) {
        return null;
      }
      const isNegative = stringValue.startsWith('-');
      const cleanValue = stringValue.replaceAll(/[^\d.]/g, '');
      if (!cleanValue) {
        return { invalidCurrency: true };
      }
      value = isNegative ? -Number.parseFloat(cleanValue) : Number.parseFloat(cleanValue);
    }

    if (Number.isNaN(value)) {
      return { invalidCurrency: true };
    }

    if (value <= 0) {
      return { invalidAmount: true };
    }

    return null;
  };
}

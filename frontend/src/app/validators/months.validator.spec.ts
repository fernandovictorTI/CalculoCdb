import { FormControl } from '@angular/forms';
import { monthsValidator } from './months.validator';

describe('monthsValidator', () => {
  let validator = monthsValidator();
  let control: FormControl;

  beforeEach(() => {
    control = new FormControl();
  });

  it('should allow empty value', () => {
    control.setValue('');
    expect(validator(control)).toBeNull();
  });

  it('should accept valid months', () => {
    control.setValue('12');
    expect(validator(control)).toBeNull();

    control.setValue('24');
    expect(validator(control)).toBeNull();

    control.setValue('2');
    expect(validator(control)).toBeNull();
  });

  it('should reject invalid months format', () => {
    control.setValue('abc');
    expect(validator(control)).toEqual({ invalidMonths: true });
  });

  it('should reject value 1', () => {
    control.setValue('1');
    expect(validator(control)).toEqual({ minMonths: true });
  });

  it('should reject value 0', () => {
    control.setValue('0');
    expect(validator(control)).toEqual({ minMonths: true });
  });

  it('should reject negative values', () => {
    control.setValue('-5');
    expect(validator(control)).toEqual({ minMonths: true });
  });

  it('should accept only integers', () => {
    control.setValue('12.5');
    expect(validator(control)).toEqual({ invalidMonths: true });
  });
});

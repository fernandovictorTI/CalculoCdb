import { FormControl } from '@angular/forms';
import { currencyValidator } from './currency.validator';

describe('currencyValidator', () => {
  let validator = currencyValidator();
  let control: FormControl;

  beforeEach(() => {
    control = new FormControl();
  });

  it('should allow empty value', () => {
    control.setValue('');
    expect(validator(control)).toBeNull();
  });

  it('should allow valid currency values', () => {
    control.setValue('1000.50');
    expect(validator(control)).toBeNull();

    control.setValue('R$ 1.000,50');
    expect(validator(control)).toBeNull();
  });

  it('should reject invalid currency', () => {
    control.setValue('abc');
    expect(validator(control)).toEqual({ invalidCurrency: true });
  });

  it('should reject zero value', () => {
    control.setValue('0');
    expect(validator(control)).toEqual({ invalidAmount: true });
  });

  it('should reject negative values', () => {
    control.setValue('-100');
    expect(validator(control)).toEqual({ invalidAmount: true });
  });

  it('should accept decimal values', () => {
    control.setValue('100.99');
    expect(validator(control)).toBeNull();
  });

  it('should accept currency formatted values', () => {
    control.setValue('R$ 10.000,00');
    expect(validator(control)).toBeNull();
  });
});

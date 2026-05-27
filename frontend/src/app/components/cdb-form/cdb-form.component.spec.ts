import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { CdbFormComponent } from './cdb-form.component';

describe('CdbFormComponent', () => {
  let component: CdbFormComponent;
  let fixture: ComponentFixture<CdbFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CdbFormComponent, ReactiveFormsModule],
    }).compileComponents();

    fixture = TestBed.createComponent(CdbFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize form with null value and empty months', () => {
    expect(component.form.get('amount')?.value).toBeNull();
    expect(component.form.get('months')?.value).toBe('');
  });

  it('should validate invalid currency value', () => {
    const control = component.form.get('amount');
    control?.setValue('abc');
    expect(control?.hasError('invalidCurrency')).toBeTruthy();
  });

  it('should validate months less than or equal to 1', () => {
    const control = component.form.get('months');
    control?.setValue('1');
    expect(control?.hasError('minMonths')).toBeTruthy();

    control?.setValue('0');
    expect(control?.hasError('minMonths')).toBeTruthy();
  });

  it('should allow submit with valid values', () => {
    const control = component.form.get('amount');
    control?.setValue(10000);
    control?.markAsTouched();

    const monthsControl = component.form.get('months');
    monthsControl?.setValue('12');
    monthsControl?.markAsTouched();

    expect(component.form.valid).toBeTruthy();
  });

  it('should emit submit event with correct payload', () => {
    vi.spyOn(component.submitEvent, 'emit');

    component.form.get('amount')?.setValue(10000);
    component.form.get('months')?.setValue('12');

    component.onSubmit();

    expect(component.submitEvent.emit).toHaveBeenCalledWith({
      amount: 10000,
      months: 12,
    });
  });

  it('should not allow submit with invalid form', () => {
    vi.spyOn(component.submitEvent, 'emit');

    component.form.get('amount')?.setValue(null);
    component.form.get('months')?.setValue('');

    component.onSubmit();

    expect(component.submitEvent.emit).not.toHaveBeenCalled();
  });

  it('should display error message for invalid amount', () => {
    const control = component.form.get('amount');
    control?.setValue(null);
    control?.markAsTouched();

    expect(component.amountErrorMessage).toBe('Valor é obrigatório');

    control?.setValue('abc');
    expect(component.amountErrorMessage).toBe('Valor monetário inválido');

    control?.setValue(0);
    expect(component.amountErrorMessage).toBe('Valor deve ser maior que zero');
  });

  it('should display error message for invalid months', () => {
    const control = component.form.get('months');
    control?.setValue('');
    control?.markAsTouched();

    expect(component.monthsErrorMessage).toBe('Quantidade de meses é obrigatória');

    control?.setValue('1');
    expect(component.monthsErrorMessage).toBe('Quantidade de meses deve ser maior que 1');
  });

  it('should disable form controls when loading', () => {
    component.isLoading = true;
    expect(component.isLoading).toBeTruthy();
    expect(component.form.disabled).toBeTruthy();
  });

  it('should re-enable form controls when loading ends', () => {
    component.isLoading = true;
    component.isLoading = false;
    expect(component.form.disabled).toBeFalsy();
  });

  it('should not submit when form is loading', () => {
    vi.spyOn(component.submitEvent, 'emit');

    component.form.get('amount')?.setValue(10000);
    component.form.get('months')?.setValue('12');
    component.isLoading = true;

    component.onSubmit();

    expect(component.submitEvent.emit).not.toHaveBeenCalled();
  });

  it('should emit submit event with decimal value', () => {
    vi.spyOn(component.submitEvent, 'emit');

    component.form.get('amount')?.setValue(10500.5);
    component.form.get('months')?.setValue('12');

    component.onSubmit();

    expect(component.submitEvent.emit).toHaveBeenCalledWith({
      amount: 10500.5,
      months: 12,
    });
  });
});

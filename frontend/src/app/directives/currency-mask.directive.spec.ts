import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { CurrencyMaskDirective } from './currency-mask.directive';

@Component({
  standalone: true,
  imports: [CurrencyMaskDirective, ReactiveFormsModule],
  template: `<input appCurrencyMask [formControl]="control" />`,
})
class TestHostComponent {
  control = new FormControl<number | null>(null);
}

describe('CurrencyMaskDirective', () => {
  let fixture: ComponentFixture<TestHostComponent>;
  let input: HTMLInputElement;
  let control: FormControl<number | null>;

  function pressKey(key: string, options: { ctrlKey?: boolean; metaKey?: boolean } = {}): void {
    input.dispatchEvent(
      new KeyboardEvent('keydown', { key, bubbles: true, cancelable: true, ...options })
    );
  }

  function paste(text: string): void {
    const event = new Event('paste', { bubbles: true, cancelable: true }) as ClipboardEvent;
    Object.defineProperty(event, 'clipboardData', {
      value: { getData: (_format: string) => text },
    });
    input.dispatchEvent(event);
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TestHostComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(TestHostComponent);
    fixture.detectChanges();
    input = fixture.nativeElement.querySelector('input');
    control = fixture.componentInstance.control;
  });

  it('should attach directive to the input', () => {
    expect(input).toBeTruthy();
  });

  it('should display empty string when control value is null', () => {
    control.setValue(null);
    fixture.detectChanges();
    expect(input.value).toBe('');
  });

  it('should format a positive number via writeValue', () => {
    control.setValue(1000);
    fixture.detectChanges();
    expect(input.value).toContain('1');
    expect(control.value).toBe(1000);
  });

  it('should clear display for zero or negative via writeValue', () => {
    control.setValue(0);
    fixture.detectChanges();
    expect(input.value).toBe('');

    control.setValue(-50);
    fixture.detectChanges();
    expect(input.value).toBe('');
  });

  it('should accumulate digits on keydown', () => {
    pressKey('1');
    pressKey('0');
    pressKey('0');
    expect(control.value).toBeCloseTo(1.0);
  });

  it('should set control to null when all digits are removed via Backspace', () => {
    pressKey('5');
    pressKey('Backspace');
    expect(control.value).toBeNull();
  });

  it('should remove last digit on Backspace', () => {
    pressKey('1');
    pressKey('0');
    pressKey('Backspace');
    expect(control.value).toBeCloseTo(0.01);
  });

  it('should remove last digit on Delete', () => {
    pressKey('5');
    pressKey('0');
    pressKey('Delete');
    expect(control.value).toBeCloseTo(0.05);
  });

  it('should handle paste of numeric text', () => {
    paste('1000');
    expect(control.value).toBeCloseTo(10.0);
  });

  it('should strip non-numeric characters on paste', () => {
    paste('R$ 50,00');
    expect(control.value).toBeCloseTo(50.0);
  });

  it('should ignore empty paste', () => {
    paste('abc');
    expect(control.value).toBeNull();
  });

  it('should mark control as touched on blur', () => {
    expect(control.touched).toBe(false);
    input.dispatchEvent(new Event('blur', { bubbles: true }));
    expect(control.touched).toBe(true);
  });

  it('should prevent drop event', () => {
    const event = new Event('drop', { bubbles: true, cancelable: true });
    const notPrevented = input.dispatchEvent(event);
    expect(notPrevented).toBe(false);
  });

  it('should disable input when control is disabled', () => {
    control.disable();
    fixture.detectChanges();
    expect(input.disabled).toBe(true);
  });

  it('should re-enable input when control is enabled', () => {
    control.disable();
    fixture.detectChanges();
    control.enable();
    fixture.detectChanges();
    expect(input.disabled).toBe(false);
  });

  it('should ignore ctrl+key combinations', () => {
    control.setValue(500);
    fixture.detectChanges();
    const valueBefore = input.value;
    pressKey('a', { ctrlKey: true });
    expect(input.value).toBe(valueBefore);
  });

  it('should ignore meta+key combinations', () => {
    control.setValue(500);
    fixture.detectChanges();
    const valueBefore = input.value;
    pressKey('a', { metaKey: true });
    expect(input.value).toBe(valueBefore);
  });

  it('should allow passthrough navigation keys', () => {
    pressKey('1');
    const currentValue = control.value;
    pressKey('Tab');
    pressKey('ArrowLeft');
    pressKey('ArrowRight');
    expect(control.value).toBe(currentValue);
  });
});

import { Directive, ElementRef, HostListener, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

const CURRENCY_FORMATTER = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

@Directive({
  selector: 'input[appCurrencyMask]',
  standalone: true,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CurrencyMaskDirective),
      multi: true,
    },
  ],
})
export class CurrencyMaskDirective implements ControlValueAccessor {
  private rawCents = 0;
  private onChange: (value: number | null) => void = () => { };
  private onTouched: () => void = () => { };

  constructor(private readonly el: ElementRef<HTMLInputElement>) { }

  @HostListener('keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    if (event.ctrlKey || event.metaKey) return;

    if (event.key === 'Backspace' || event.key === 'Delete') {
      this.rawCents = Math.floor(this.rawCents / 10);
      this.refreshDisplay();
      event.preventDefault();
      return;
    }

    if (/^\d$/.test(event.key)) {
      this.rawCents = this.rawCents * 10 + Number.parseInt(event.key, 10);
      this.refreshDisplay();
      event.preventDefault();
      return;
    }

    const passthroughKeys = ['Tab', 'Enter', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End'];
    if (!passthroughKeys.includes(event.key)) {
      event.preventDefault();
    }
  }

  @HostListener('paste', ['$event'])
  onPaste(event: ClipboardEvent): void {
    event.preventDefault();
    const digits = (event.clipboardData?.getData('text') ?? '').replaceAll(/\D/g, '');
    if (!digits) return;
    this.rawCents = Number.parseInt(String(this.rawCents) + digits, 10);
    this.refreshDisplay();
  }

  @HostListener('drop', ['$event'])
  onDrop(event: DragEvent): void {
    event.preventDefault();
  }

  @HostListener('blur')
  onBlur(): void {
    this.onTouched();
  }

  private refreshDisplay(): void {
    const numValue = this.rawCents / 100;
    this.el.nativeElement.value = this.rawCents > 0 ? CURRENCY_FORMATTER.format(numValue) : '';
    this.onChange(this.rawCents > 0 ? numValue : null);
  }

  writeValue(value: number | null): void {
    this.rawCents = value != null && value > 0 ? Math.round(value * 100) : 0;
    this.el.nativeElement.value = this.rawCents > 0 ? CURRENCY_FORMATTER.format(this.rawCents / 100) : '';
  }

  registerOnChange(fn: (value: number | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.el.nativeElement.disabled = isDisabled;
  }
}

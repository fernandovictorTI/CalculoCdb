import {
  Component,
  Input,
  Output,
  EventEmitter,
  ChangeDetectionStrategy,
} from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { currencyValidator } from '../../validators/currency.validator';
import { monthsValidator } from '../../validators/months.validator';
import { CdbCalculationRequest } from '../../models/cdb-calculation.models';
import { CurrencyMaskDirective } from '../../directives/currency-mask.directive';

@Component({
  selector: 'app-cdb-form',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyMaskDirective],
  templateUrl: './cdb-form.component.html',
  styleUrl: './cdb-form.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CdbFormComponent {
  @Output() submitEvent = new EventEmitter<CdbCalculationRequest>();

  @Input() set isLoading(value: boolean) {
    this._isLoading = value;
    value ? this.form.disable({ emitEvent: false }) : this.form.enable({ emitEvent: false });
  }
  get isLoading(): boolean { return this._isLoading; }
  private _isLoading = false;

  form: FormGroup;

  constructor(private readonly fb: FormBuilder) {
    this.form = this.fb.group({
      amount: [null, [Validators.required, currencyValidator()]],
      months: ['', [Validators.required, monthsValidator()]],
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.isLoading) return;

    const amount: number = this.form.get('amount')?.value ?? 0;
    const months = Number.parseInt(String(this.form.get('months')?.value), 10);

    this.submitEvent.emit({ amount, months });
  }

  get amountControl() { return this.form.get('amount'); }
  get monthsControl() { return this.form.get('months'); }

  get isAmountInvalid(): boolean { return this.amountControl?.invalid && this.amountControl?.touched || false; }
  get isMonthsInvalid(): boolean { return this.monthsControl?.invalid && this.monthsControl?.touched || false; }

  get amountErrorMessage(): string {
    const control = this.amountControl;
    if (control?.hasError('required')) return 'Valor é obrigatório';
    if (control?.hasError('invalidCurrency')) return 'Valor monetário inválido';
    if (control?.hasError('invalidAmount')) return 'Valor deve ser maior que zero';
    return '';
  }

  get monthsErrorMessage(): string {
    const control = this.monthsControl;
    if (control?.hasError('required')) return 'Quantidade de meses é obrigatória';
    if (control?.hasError('invalidMonths')) return 'Apenas números inteiros são aceitos';
    if (control?.hasError('minMonths')) return 'Quantidade de meses deve ser maior que 1';
    return '';
  }
}

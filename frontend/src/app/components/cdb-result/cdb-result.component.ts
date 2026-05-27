import { Component, Input, ChangeDetectionStrategy } from '@angular/core';
import { CdbCalculationResponse } from '../../models/cdb-calculation.models';

@Component({
  selector: 'app-cdb-result',
  standalone: true,
  imports: [],
  templateUrl: './cdb-result.component.html',
  styleUrl: './cdb-result.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CdbResultComponent {
  @Input() result: CdbCalculationResponse | null = null;

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value);
  }
}

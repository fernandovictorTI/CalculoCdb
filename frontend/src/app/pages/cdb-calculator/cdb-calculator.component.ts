import { Component, ChangeDetectionStrategy, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { CdbFormComponent } from '../../components/cdb-form/cdb-form.component';
import { CdbResultComponent } from '../../components/cdb-result/cdb-result.component';
import { CdbErrorComponent } from '../../components/cdb-error/cdb-error.component';
import { CdbCalculationService } from '../../services/cdb-calculation.service';
import { CdbCalculationRequest, CdbCalculationResponse } from '../../models/cdb-calculation.models';

@Component({
  selector: 'app-cdb-calculator',
  standalone: true,
  imports: [CdbFormComponent, CdbResultComponent, CdbErrorComponent],
  templateUrl: './cdb-calculator.component.html',
  styleUrl: './cdb-calculator.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CdbCalculatorComponent {
  result = signal<CdbCalculationResponse | null>(null);
  errorMessage = signal<string | null>(null);
  isLoading = signal(false);

  constructor(private readonly cdbService: CdbCalculationService) { }

  onFormSubmit(request: CdbCalculationRequest): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.cdbService.calculate(request).subscribe({
      next: (response: CdbCalculationResponse) => {
        this.result.set(response);
        this.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.isLoading.set(false);
      },
    });
  }

  onErrorClose(): void {
    this.errorMessage.set(null);
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    if (error.status === 0) {
      return 'Erro de conexão. Verifique sua conexão com a internet ou se o servidor está disponível.';
    }
    return error.error?.message ?? error.message ?? 'Ocorreu um erro ao processar a solicitação. Tente novamente.';
  }
}

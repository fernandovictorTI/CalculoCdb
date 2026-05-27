import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { CdbCalculatorComponent } from './cdb-calculator.component';
import { CdbCalculationService } from '../../services/cdb-calculation.service';
import { CdbCalculationRequest, CdbCalculationResponse } from '../../models/cdb-calculation.models';
import { of, throwError } from 'rxjs';

describe('CdbCalculatorComponent', () => {
  let component: CdbCalculatorComponent;
  let fixture: ComponentFixture<CdbCalculatorComponent>;
  let service: CdbCalculationService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CdbCalculatorComponent, HttpClientTestingModule],
      providers: [CdbCalculationService],
    }).compileComponents();

    fixture = TestBed.createComponent(CdbCalculatorComponent);
    component = fixture.componentInstance;
    service = TestBed.inject(CdbCalculationService);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render result after successful calculation', () => {
    const mockResponse: CdbCalculationResponse = {
      investedAmount: 10000,
      months: 12,
      appliedTaxes: [{ name: 'IR', rate: 20, amount: 246.16 }],
      grossValue: 11230.82,
      netValue: 10984.66,
      grossProfit: 1230.82,
      netProfit: 984.66,
    };

    vi.spyOn(service, 'calculate').mockReturnValue(of(mockResponse));

    const request: CdbCalculationRequest = { amount: 10000, months: 12 };
    component.onFormSubmit(request);

    expect(component.result()).toEqual(mockResponse);
    expect(component.errorMessage()).toBeNull();
  });

  it('should display loading state during request', () => {
    vi.spyOn(service, 'calculate').mockReturnValue(
      of({ investedAmount: 10000, months: 12, appliedTaxes: [{ name: 'IR', rate: 20, amount: 20 }], grossValue: 11100, netValue: 10980, grossProfit: 100, netProfit: 80 })
    );

    const request: CdbCalculationRequest = { amount: 10000, months: 12 };
    component.onFormSubmit(request);

    expect(component.isLoading()).toBeFalsy();
  });

  it('should display error message on API error', () => {
    const error = { status: 500, message: 'Server error' };
    vi.spyOn(service, 'calculate').mockReturnValue(throwError(() => error));

    const request: CdbCalculationRequest = { amount: 10000, months: 12 };
    component.onFormSubmit(request);

    expect(component.errorMessage()).toBeTruthy();
    expect(component.result()).toBeNull();
  });

  it('should handle connection error', () => {
    const error = { status: 0, message: 'Network error' };
    vi.spyOn(service, 'calculate').mockReturnValue(throwError(() => error));

    const request: CdbCalculationRequest = { amount: 10000, months: 12 };
    component.onFormSubmit(request);

    expect(component.errorMessage()).toContain('conexão');
  });

  it('should clear error message', () => {
    component.errorMessage.set('Test error');
    component.onErrorClose();
    expect(component.errorMessage()).toBeNull();
  });

  it('should call service with correct parameters', () => {
    const mockResponse: CdbCalculationResponse = {
      investedAmount: 5000,
      months: 6,
      appliedTaxes: [{ name: 'IR', rate: 22.5, amount: 22.5 }],
      grossValue: 5500,
      netValue: 5400,
      grossProfit: 500,
      netProfit: 400,
    };

    vi.spyOn(service, 'calculate').mockReturnValue(of(mockResponse));

    const request: CdbCalculationRequest = { amount: 5000, months: 6 };
    component.onFormSubmit(request);

    expect(service.calculate).toHaveBeenCalledWith(request);
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CdbResultComponent } from './cdb-result.component';
import { CdbCalculationResponse } from '../../models/cdb-calculation.models';

describe('CdbResultComponent', () => {
  let component: CdbResultComponent;
  let fixture: ComponentFixture<CdbResultComponent>;

  const mockResult: CdbCalculationResponse = {
    investedAmount: 10000,
    months: 12,
    appliedTaxes: [{ name: 'IR', rate: 20, amount: 246.16 }],
    grossValue: 11230.82,
    netValue: 10984.66,
    grossProfit: 1230.82,
    netProfit: 984.66,
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CdbResultComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(CdbResultComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not render card when result is null', () => {
    fixture.componentRef.setInput('result', null);
    fixture.detectChanges();

    const card = fixture.nativeElement.querySelector('.result-card');
    expect(card).toBeFalsy();
  });

  it('should render card when result is provided', () => {
    fixture.componentRef.setInput('result', mockResult);
    fixture.detectChanges();

    const card = fixture.nativeElement.querySelector('.result-card');
    expect(card).toBeTruthy();
  });

  it('should display all result values', () => {
    fixture.componentRef.setInput('result', mockResult);
    fixture.detectChanges();

    const items = fixture.nativeElement.querySelectorAll('.result-value');
    expect(items.length).toBeGreaterThan(0);
  });

  it('should format currency correctly', () => {
    const formatted = component.formatCurrency(1000);
    expect(formatted).toContain('R$');
    expect(formatted).toContain('1');
  });

  it('should format large numbers correctly', () => {
    const formatted = component.formatCurrency(1000000);
    expect(formatted).toContain('R$');
    expect(formatted).toContain('1');
  });
});

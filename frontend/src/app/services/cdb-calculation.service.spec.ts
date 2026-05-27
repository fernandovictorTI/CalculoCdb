import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { CdbCalculationService } from './cdb-calculation.service';
import { CdbCalculationRequest, CdbCalculationResponse } from '../models/cdb-calculation.models';

describe('CdbCalculationService', () => {
  let service: CdbCalculationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [CdbCalculationService],
    });

    service = TestBed.inject(CdbCalculationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should call correct endpoint', () => {
    const request: CdbCalculationRequest = {
      amount: 10000,
      months: 12,
    };

    const response: CdbCalculationResponse = {
      investedAmount: 10000,
      months: 12,
      appliedTaxes: [{ name: 'IR', rate: 20, amount: 246.16 }],
      grossValue: 11230.82,
      netValue: 10984.66,
      grossProfit: 1230.82,
      netProfit: 984.66,
    };

    service.calculate(request).subscribe((result) => {
      expect(result).toEqual(response);
    });

    const req = httpMock.expectOne('https://localhost:7253/api/investments/cdb/calculate');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(response);
  });

  it('should send correct payload', () => {
    const request: CdbCalculationRequest = {
      amount: 5000,
      months: 6,
    };

    service.calculate(request).subscribe();

    const req = httpMock.expectOne('https://localhost:7253/api/investments/cdb/calculate');
    expect(req.request.body).toEqual({
      amount: 5000,
      months: 6,
    });
    req.flush({});
  });

  it('should handle API error', () => {
    const request: CdbCalculationRequest = {
      amount: 10000,
      months: 12,
    };

    service.calculate(request).subscribe({
      next: () => expect.unreachable('should have failed'),
      error: (error) => {
        expect(error.status).toBe(500);
      },
    });

    const req = httpMock.expectOne('https://localhost:7253/api/investments/cdb/calculate');
    req.flush({ message: 'Server error' }, { status: 500, statusText: 'Server Error' });
  });
});

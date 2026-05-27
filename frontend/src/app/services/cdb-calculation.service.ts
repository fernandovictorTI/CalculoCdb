import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CdbCalculationRequest,
  CdbCalculationResponse,
} from '../models/cdb-calculation.models';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class CdbCalculationService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(private readonly http: HttpClient) { }

  calculate(
    request: CdbCalculationRequest
  ): Observable<CdbCalculationResponse> {
    return this.http.post<CdbCalculationResponse>(
      `${this.baseUrl}/cdb/calculate`,
      request
    );
  }
}

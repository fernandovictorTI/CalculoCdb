export interface CdbCalculationRequest {
  amount: number;
  months: number;
}

export interface AppliedTax {
  name: string;
  rate: number;
  amount: number;
}

export interface CdbCalculationResponse {
  investedAmount: number;
  months: number;
  appliedTaxes: AppliedTax[];
  grossValue: number;
  netValue: number;
  grossProfit: number;
  netProfit: number;
}

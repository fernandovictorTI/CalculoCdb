using CalculoCDB.Application.Strategies;

namespace CalculoCDB.Application.Dtos;

public record CdbCalculationResponse(
    decimal InvestedAmount,
    int Months,
    IReadOnlyList<AppliedTax> AppliedTaxes,
    decimal GrossValue,
    decimal NetValue,
    decimal GrossProfit,
    decimal NetProfit);

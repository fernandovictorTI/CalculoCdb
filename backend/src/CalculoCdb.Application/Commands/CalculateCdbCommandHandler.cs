using CalculoCDB.Application.Dtos;
using CalculoCDB.Application.Strategies;
using Microsoft.Extensions.Logging;

namespace CalculoCDB.Application.Commands;

public class CalculateCdbCommandHandler(
    IMonthlyRateStrategy rateStrategy,
    AggregateTaxStrategy taxStrategy,
    ILogger<CalculateCdbCommandHandler> logger)
{
    private const int Precision = 8;

    public CdbCalculationResponse Handle(CalculateCdbCommand command)
    {
        logger.LogInformation("Starting CDB calculation. Amount: {Amount}, Months: {Months}", command.Amount, command.Months);

        var monthlyRate = rateStrategy.GetMonthlyRate();
        logger.LogDebug("Monthly rate resolved: {MonthlyRate}", monthlyRate);

        var finalValue = CalculateFinalValue(command.Amount, command.Months, monthlyRate);
        var grossProfit = Math.Round(finalValue - command.Amount, Precision, MidpointRounding.AwayFromZero);
        var appliedTaxes = taxStrategy.ApplyAll(grossProfit, command.Months);
        var totalTax = appliedTaxes.Sum(t => t.Amount);
        var netProfit = Math.Round(grossProfit - totalTax, Precision, MidpointRounding.AwayFromZero);
        var grossValue = Math.Round(command.Amount + grossProfit, Precision, MidpointRounding.AwayFromZero);
        var netValue = Math.Round(command.Amount + netProfit, Precision, MidpointRounding.AwayFromZero);

        logger.LogInformation("CDB calculation completed. GrossValue: {GrossValue}, NetValue: {NetValue}, TotalTax: {TotalTax}", grossValue, netValue, totalTax);

        return new CdbCalculationResponse(command.Amount, command.Months, appliedTaxes, grossValue, netValue, grossProfit, netProfit);
    }

    private static decimal CalculateFinalValue(decimal amount, int months, decimal monthlyRate) =>
        Math.Round(amount * DecimalPow(1 + monthlyRate, months), Precision, MidpointRounding.AwayFromZero);

    private static decimal DecimalPow(decimal baseValue, int exponent)
    {
        var result = 1m;
        for (var i = 0; i < exponent; i++)
            result *= baseValue;
        return result;
    }
}

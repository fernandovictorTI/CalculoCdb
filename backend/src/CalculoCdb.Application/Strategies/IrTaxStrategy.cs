using CalculoCdb.Application.ValueObjects;

namespace CalculoCDB.Application.Strategies;

public sealed class IrTaxStrategy : ITaxStrategy
{
    public AppliedTax Apply(decimal grossProfit, int months)
    {
        var bracket = TaxBracket.ForMonths(months);
        var rate = Math.Round(bracket.Rate / 100m, 8, MidpointRounding.AwayFromZero);
        var amount = Math.Round(grossProfit * rate, 8, MidpointRounding.AwayFromZero);
        return new AppliedTax("IR", bracket.Rate, amount);
    }
}

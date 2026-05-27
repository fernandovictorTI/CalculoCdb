namespace CalculoCDB.Application.Strategies;

public sealed class AggregateTaxStrategy(IEnumerable<ITaxStrategy> taxes) : ITaxStrategy
{
    public IReadOnlyList<AppliedTax> ApplyAll(decimal grossProfit, int months)
    {
        var remaining = grossProfit;
        var results = new List<AppliedTax>();
        foreach (var tax in taxes)
        {
            var applied = tax.Apply(remaining, months);
            results.Add(applied);
            remaining -= applied.Amount;
        }
        return results;
    }

    AppliedTax ITaxStrategy.Apply(decimal grossProfit, int months)
    {
        var results = ApplyAll(grossProfit, months);
        return new AppliedTax("Aggregate", 0, results.Sum(r => r.Amount));
    }
}

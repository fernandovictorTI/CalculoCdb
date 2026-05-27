namespace CalculoCDB.Application.Strategies;

public interface ITaxStrategy
{
    AppliedTax Apply(decimal grossProfit, int months);
}

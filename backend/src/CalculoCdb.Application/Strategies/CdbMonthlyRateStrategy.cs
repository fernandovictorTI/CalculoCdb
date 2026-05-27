using CalculoCdb.Application.ValueObjects;
using CalculoCDB.Application.Settings;
using Microsoft.Extensions.Options;

namespace CalculoCDB.Application.Strategies;

public sealed class CdbMonthlyRateStrategy(IOptions<CdbRatesSettings> opts) : IMonthlyRateStrategy
{
    public decimal GetMonthlyRate()
    {
        var rates = new CdbRates(opts.Value.CdiPercentage, opts.Value.TbPercentage);
        return rates.GetMonthlyRate();
    }
}

namespace CalculoCdb.Application.ValueObjects;

public sealed record CdbRates(decimal CdiPercentage, decimal TbPercentage)
{
    public decimal CdiPercentage { get; } = CdiPercentage > 0
        ? CdiPercentage
        : throw new ArgumentOutOfRangeException(nameof(CdiPercentage), "Deve ser maior que zero.");

    public decimal TbPercentage { get; } = TbPercentage > 0
        ? TbPercentage
        : throw new ArgumentOutOfRangeException(nameof(TbPercentage), "Deve ser maior que zero.");

    public decimal GetMonthlyRate() =>
        Math.Round((CdiPercentage / 100m) * (TbPercentage / 100m), 8, MidpointRounding.AwayFromZero);
}

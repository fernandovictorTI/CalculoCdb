namespace CalculoCDB.Application.Settings;

public sealed class CdbRatesSettings
{
    public const string SectionName = "CdbRates";
    public decimal CdiPercentage { get; init; }
    public decimal TbPercentage { get; init; }
}

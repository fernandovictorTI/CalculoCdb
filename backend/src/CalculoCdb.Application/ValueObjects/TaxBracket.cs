namespace CalculoCdb.Application.ValueObjects;

public sealed record TaxBracket(decimal Rate)
{
    public static readonly TaxBracket UpTo6Months = new(22.5m);
    public static readonly TaxBracket UpTo12Months = new(20.0m);
    public static readonly TaxBracket UpTo24Months = new(17.5m);
    public static readonly TaxBracket Above24Months = new(15.0m);

    public static TaxBracket ForMonths(int months) => months switch
    {
        <= 6 => UpTo6Months,
        <= 12 => UpTo12Months,
        <= 24 => UpTo24Months,
        _ => Above24Months
    };
}

using CalculoCdb.Application.ValueObjects;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.ValueObjects;

public class TaxBracketTests
{
    [Theory]
    [InlineData(1, 22.5)]
    [InlineData(6, 22.5)]
    [InlineData(7, 20.0)]
    [InlineData(12, 20.0)]
    [InlineData(13, 17.5)]
    [InlineData(24, 17.5)]
    [InlineData(25, 15.0)]
    [InlineData(100, 15.0)]
    public void ForMonths_ReturnsCorrectRate(int months, decimal expectedRate)
    {
        // Act
        var bracket = TaxBracket.ForMonths(months);

        // Assert
        bracket.Rate.ShouldBe(expectedRate);
    }

    [Fact]
    public void UpTo6Months_HasRate_22_5()
    {
        // Act & Assert
        TaxBracket.UpTo6Months.Rate.ShouldBe(22.5m);
    }

    [Fact]
    public void UpTo12Months_HasRate_20()
    {
        // Act & Assert
        TaxBracket.UpTo12Months.Rate.ShouldBe(20.0m);
    }

    [Fact]
    public void UpTo24Months_HasRate_17_5()
    {
        // Act & Assert
        TaxBracket.UpTo24Months.Rate.ShouldBe(17.5m);
    }

    [Fact]
    public void Above24Months_HasRate_15()
    {
        // Act & Assert
        TaxBracket.Above24Months.Rate.ShouldBe(15.0m);
    }
}

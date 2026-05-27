using CalculoCDB.Application.Strategies;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.Strategies;

public class IrTaxStrategyTests
{
    private readonly IrTaxStrategy _strategy = new();

    [Theory]
    [InlineData(1, 22.5)]
    [InlineData(6, 22.5)]
    [InlineData(7, 20.0)]
    [InlineData(12, 20.0)]
    [InlineData(13, 17.5)]
    [InlineData(24, 17.5)]
    [InlineData(25, 15.0)]
    [InlineData(36, 15.0)]
    public void Apply_WithVariousMonths_ReturnsCorrectRateFromTaxBracket(int months, decimal expectedRate)
    {
        // Act
        var result = _strategy.Apply(1000m, months);

        // Assert
        result.Rate.ShouldBe(expectedRate);
    }

    [Fact]
    public void Apply_Always_ReturnsNameIR()
    {
        // Act
        var result = _strategy.Apply(1000m, 12);

        // Assert
        result.Name.ShouldBe("IR");
    }

    [Theory]
    [InlineData(1000, 1, 22.5, 225.0)]
    [InlineData(1000, 12, 20.0, 200.0)]
    [InlineData(1000, 36, 15.0, 150.0)]
    [InlineData(500, 6, 22.5, 112.5)]
    public void Apply_WithKnownInputs_ReturnsCorrectTaxAmount(
        decimal grossProfit, int months, decimal expectedRate, decimal expectedAmount)
    {
        // Act
        var result = _strategy.Apply(grossProfit, months);

        // Assert
        result.Rate.ShouldBe(expectedRate);
        result.Amount.ShouldBe(expectedAmount);
    }

    [Fact]
    public void Apply_Always_AmountEqualsGrossProfitTimesRate()
    {
        // Arrange
        const decimal grossProfit = 8331.16973461m;
        const int months = 36; // 15% bracket

        // Act
        var result = _strategy.Apply(grossProfit, months);

        // Assert
        var expectedAmount = Math.Round(grossProfit * (result.Rate / 100m), 8, MidpointRounding.AwayFromZero);
        result.Amount.ShouldBe(expectedAmount);
    }
}

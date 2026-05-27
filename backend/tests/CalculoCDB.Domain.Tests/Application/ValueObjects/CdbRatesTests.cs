using CalculoCdb.Application.ValueObjects;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.ValueObjects;

public class CdbRatesTests
{
    [Theory]
    [InlineData(0.9, 108, 0.00972)]
    [InlineData(1.0, 100, 0.01)]
    [InlineData(0.5, 120, 0.006)]
    public void GetMonthlyRate_ReturnsCorrectRate(decimal cdi, decimal tb, decimal expectedRate)
    {
        // Arrange
        var rates = new CdbRates(cdi, tb);

        // Act
        var monthlyRate = rates.GetMonthlyRate();

        // Assert
        monthlyRate.ShouldBe(expectedRate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenCdiPercentageIsInvalid(decimal invalidCdi)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CdbRates(invalidCdi, 108));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenTbPercentageIsInvalid(decimal invalidTb)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new CdbRates(0.9m, invalidTb));
    }
}

using CalculoCdb.Application.ValueObjects;
using CalculoCDB.Application.Commands;
using CalculoCDB.Application.Strategies;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.Commands;

public class CalculateCdbCommandHandlerTests
{
    private readonly IEnumerable<ITaxStrategy> taxStrategy = [new IrTaxStrategy()];
    private readonly Mock<ILogger<CalculateCdbCommandHandler>> loggerMock = new();

    private CalculateCdbCommandHandler CreateHandler(decimal cdi = 0.9m, decimal tb = 108m)
    {
        var rate = new CdbRates(cdi, tb);

        var mock = new Mock<IMonthlyRateStrategy>();
        mock.Setup(x => x.GetMonthlyRate())
            .Returns(rate.GetMonthlyRate());

        return new CalculateCdbCommandHandler(mock.Object, new AggregateTaxStrategy(taxStrategy), loggerMock.Object);
    }

    [Theory]
    [InlineData(1, 22.5)]
    [InlineData(6, 22.5)]
    [InlineData(7, 20.0)]
    [InlineData(12, 20.0)]
    [InlineData(13, 17.5)]
    [InlineData(24, 17.5)]
    [InlineData(25, 15.0)]
    [InlineData(36, 15.0)]
    public void Handle_WithVariousMonths_ReturnsCorrectTaxPercentage(int months, decimal expectedTax)
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(1000m, months);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.AppliedTaxes[0].Rate.ShouldBe(expectedTax);
    }

    [Fact]
    public void Handle_WithKnownInputs_ReturnsExpectedCalculatedValues()
    {
        // Arrange
        // CDI=0.9%, TB=108% → monthly rate = (0.9/100) * (108/100) = 0.00972
        // Amount=1000, Months=1, bracket=22.5%
        // FinalValue = 1000 * 1.00972^1 = 1009.72
        // GrossProfit = 9.72 | NetProfit = 9.72 * (1 - 0.225) = 7.533
        var handler = CreateHandler(cdi: 0.9m, tb: 108m);
        var command = new CalculateCdbCommand(1000m, 1);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.GrossValue.ShouldBe(1009.72m);
        result.NetValue.ShouldBe(1007.533m);
        result.GrossProfit.ShouldBe(9.72m);
        result.NetProfit.ShouldBe(7.533m);
    }

    [Fact]
    public void Handle_Always_EchoesInvestedAmountAndMonths()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(5000m, 12);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.InvestedAmount.ShouldBe(5000m);
        result.Months.ShouldBe(12);
    }


    [Fact]
    public void Handle_Always_GrossValueIsGreaterThanInvestedAmount()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.GrossValue.ShouldBeGreaterThan(result.InvestedAmount);
    }

    [Fact]
    public void Handle_Always_NetValueIsGreaterThanInvestedAmount()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.NetValue.ShouldBeGreaterThan(result.InvestedAmount);
    }

    [Fact]
    public void Handle_Always_GrossValueIsGreaterThanNetValue()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.GrossValue.ShouldBeGreaterThan(result.NetValue);
    }

    [Fact]
    public void Handle_Always_GrossProfitIsGreaterThanNetProfit()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.GrossProfit.ShouldBeGreaterThan(result.NetProfit);
    }

    [Fact]
    public void Handle_GrossValueEqualsInvestedAmountPlusGrossProfit()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(3000m, 18);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.GrossValue.ShouldBe(result.InvestedAmount + result.GrossProfit);
    }

    [Fact]
    public void Handle_NetValueEqualsInvestedAmountPlusNetProfit()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new CalculateCdbCommand(3000m, 18);

        // Act
        var result = handler.Handle(command);

        // Assert
        result.NetValue.ShouldBe(result.InvestedAmount + result.NetProfit);
    }

    [Fact]
    public void Handle_WithLongerPeriod_ReturnsHigherGrossProfit()
    {
        // Arrange
        var handler = CreateHandler();
        var shortCommand = new CalculateCdbCommand(1000m, 6);
        var longCommand = new CalculateCdbCommand(1000m, 24);

        // Act
        var shortResult = handler.Handle(shortCommand);
        var longResult = handler.Handle(longCommand);

        // Assert
        longResult.GrossProfit.ShouldBeGreaterThan(shortResult.GrossProfit);
    }

    [Fact]
    public void Handle_WithLargerAmount_ReturnsHigherGrossProfit()
    {
        // Arrange
        var handler = CreateHandler();
        var smallCommand = new CalculateCdbCommand(1000m, 12);
        var largeCommand = new CalculateCdbCommand(2000m, 12);

        // Act
        var smallResult = handler.Handle(smallCommand);
        var largeResult = handler.Handle(largeCommand);

        // Assert
        largeResult.GrossProfit.ShouldBeGreaterThan(smallResult.GrossProfit);
    }

    [Fact]
    public void Handle_WithHigherCdiRate_ReturnsHigherGrossProfit()
    {
        // Arrange
        var lowCdiHandler = CreateHandler(cdi: 0.5m, tb: 108m);
        var highCdiHandler = CreateHandler(cdi: 1.5m, tb: 108m);
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var lowResult = lowCdiHandler.Handle(command);
        var highResult = highCdiHandler.Handle(command);

        // Assert
        highResult.GrossProfit.ShouldBeGreaterThan(lowResult.GrossProfit);
    }

    [Fact]
    public void Handle_WithHigherTbRate_ReturnsHigherGrossProfit()
    {
        // Arrange
        var lowTbHandler = CreateHandler(cdi: 0.9m, tb: 100m);
        var highTbHandler = CreateHandler(cdi: 0.9m, tb: 120m);
        var command = new CalculateCdbCommand(1000m, 12);

        // Act
        var lowResult = lowTbHandler.Handle(command);
        var highResult = highTbHandler.Handle(command);

        // Assert
        highResult.GrossProfit.ShouldBeGreaterThan(lowResult.GrossProfit);
    }
}

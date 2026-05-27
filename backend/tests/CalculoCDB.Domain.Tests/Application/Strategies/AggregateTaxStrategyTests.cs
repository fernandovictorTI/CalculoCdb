using CalculoCDB.Application.Strategies;
using Moq;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.Strategies;

public class AggregateTaxStrategyTests
{
    private static Mock<ITaxStrategy> CreateTaxMock(string name, decimal rate) =>
        CreateTaxMock(name, rate, profit => Math.Round(profit * (rate / 100m), 8));

    private static Mock<ITaxStrategy> CreateTaxMock(string name, decimal rate, Func<decimal, decimal> amountFn)
    {
        var mock = new Mock<ITaxStrategy>();
        mock.Setup(t => t.Apply(It.IsAny<decimal>(), It.IsAny<int>()))
            .Returns((decimal profit, int _) => new AppliedTax(name, rate, amountFn(profit)));
        return mock;
    }

    [Fact]
    public void ApplyAll_WithSingleStrategy_ReturnsSingleEntry()
    {
        // Arrange
        var taxMock = CreateTaxMock("IR", 15m);
        var aggregate = new AggregateTaxStrategy([taxMock.Object]);

        // Act
        var results = aggregate.ApplyAll(1000m, 12);

        // Assert
        results.ShouldHaveSingleItem();
        results[0].Name.ShouldBe("IR");
    }

    [Fact]
    public void ApplyAll_WithMultipleStrategies_ReturnsOneEntryPerStrategy()
    {
        // Arrange
        var aggregate = new AggregateTaxStrategy([
            CreateTaxMock("IR", 15m).Object,
            CreateTaxMock("Governo", 5m).Object
        ]);

        // Act
        var results = aggregate.ApplyAll(1000m, 12);

        // Assert
        results.Count.ShouldBe(2);
        results[0].Name.ShouldBe("IR");
        results[1].Name.ShouldBe("Governo");
    }

    [Fact]
    public void ApplyAll_SecondTaxAppliesOnRemainingAfterFirst()
    {
        // Arrange
        // primeira taxa: 10% de 1000 = 100 → restam 900
        // segunda taxa: deve receber 900, não 1000
        const decimal grossProfit = 1000m;
        const decimal firstRate = 10m;
        const decimal firstAmount = 100m;   // 10% de 1000
        const decimal secondInputExpected = 900m; // 1000 - 100

        var firstMock = new Mock<ITaxStrategy>();
        firstMock.Setup(t => t.Apply(grossProfit, It.IsAny<int>()))
                 .Returns(new AppliedTax("First", firstRate, firstAmount));

        var secondMock = new Mock<ITaxStrategy>();
        secondMock.Setup(t => t.Apply(secondInputExpected, It.IsAny<int>()))
                  .Returns(new AppliedTax("Second", 5m, 45m));

        var aggregate = new AggregateTaxStrategy([firstMock.Object, secondMock.Object]);

        // Act
        var results = aggregate.ApplyAll(grossProfit, 12);

        // Assert
        results.Count.ShouldBe(2);
        secondMock.Verify(t => t.Apply(secondInputExpected, It.IsAny<int>()), Times.Once());
        results[1].Amount.ShouldBe(45m);
    }

    [Fact]
    public void ApplyAll_WithNoStrategies_ReturnsEmptyList()
    {
        // Arrange
        var aggregate = new AggregateTaxStrategy([]);

        // Act
        var results = aggregate.ApplyAll(1000m, 12);

        // Assert
        results.ShouldBeEmpty();
    }

    [Fact]
    public void ITaxStrategyApply_ReturnsSumOfAllTaxAmounts()
    {
        // Arrange
        ITaxStrategy aggregate = new AggregateTaxStrategy([
            CreateTaxMock("IR", 15m).Object,     // 15% de 1000 = 150
            CreateTaxMock("Governo", 5m).Object  // 5% de 850 (1000-150) = 42.5
        ]);

        // Act
        var result = aggregate.Apply(1000m, 12);

        // Assert
        result.Amount.ShouldBe(150m + 42.5m);
    }

    [Fact]
    public void ApplyAll_TotalAmountEqualsGrossProfitMinusNetProfit()
    {
        // Arrange
        const decimal grossProfit = 1000m;
        var aggregate = new AggregateTaxStrategy([
            CreateTaxMock("IR", 15m).Object,
            CreateTaxMock("Governo", 5m).Object
        ]);

        // Act
        var results = aggregate.ApplyAll(grossProfit, 12);
        var totalTax = results.Sum(r => r.Amount);

        // Assert
        var netProfit = grossProfit - totalTax;
        netProfit.ShouldBeGreaterThan(0);
        netProfit.ShouldBeLessThan(grossProfit);
    }
}

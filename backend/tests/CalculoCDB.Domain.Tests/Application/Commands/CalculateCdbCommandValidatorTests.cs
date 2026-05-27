using CalculoCDB.Application.Commands;
using Shouldly;
using Xunit;

namespace CalculoCDB.UnitTests.Application.Commands;

public class CalculateCdbCommandValidatorTests
{
    private readonly CalculateCdbCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_ShouldBeValid()
    {
        // Arrange
        var command = new CalculateCdbCommand(1000m, 2);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_ValueNotGreaterThanZero_ShouldHaveValueError(decimal value)
    {
        // Arrange
        var command = new CalculateCdbCommand(value, 2);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e =>
            e.PropertyName == nameof(CalculateCdbCommand.Amount) &&
            e.ErrorMessage == "O valor deve ser maior que zero.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_MonthsNotGreaterThanOne_ShouldHaveMonthsError(int months)
    {
        // Arrange
        var command = new CalculateCdbCommand(1000m, months);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e =>
            e.PropertyName == nameof(CalculateCdbCommand.Months) &&
            e.ErrorMessage == "O prazo em meses deve ser maior que 1.");
    }

    [Fact]
    public void Validate_BothFieldsInvalid_ShouldHaveTwoErrors()
    {
        // Arrange
        var command = new CalculateCdbCommand(0m, 1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.Count.ShouldBe(2);
    }
}

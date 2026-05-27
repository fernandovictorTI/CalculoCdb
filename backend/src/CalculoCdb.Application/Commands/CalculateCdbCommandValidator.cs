using FluentValidation;

namespace CalculoCDB.Application.Commands;

public class CalculateCdbCommandValidator : AbstractValidator<CalculateCdbCommand>
{
    public CalculateCdbCommandValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("O valor deve ser maior que zero.");

        RuleFor(x => x.Months)
            .GreaterThan(1)
            .WithMessage("O prazo em meses deve ser maior que 1.");
    }
}

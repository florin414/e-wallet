using FluentValidation;

namespace DigitalWallet.Grpc.Validation;

public sealed class DepositRequestValidator : AbstractValidator<DepositRequest>
{
    public DepositRequestValidator()
    {
        RuleFor(x => x.WalletId)
            .NotEmpty()
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("must be a valid GUID");

        RuleFor(x => x.Amount)
            .Must(value => !double.IsNaN(value) && !double.IsInfinity(value))
            .WithMessage("must be a finite number")
            .GreaterThan(0)
            .WithMessage("must be greater than 0");
    }
}


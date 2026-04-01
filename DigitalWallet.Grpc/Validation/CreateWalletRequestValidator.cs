using FluentValidation;

namespace DigitalWallet.Grpc.Validation;

public sealed class CreateWalletRequestValidator : AbstractValidator<CreateWalletRequest>
{
    public CreateWalletRequestValidator()
    {
        RuleFor(x => x.WalletId)
            .NotEmpty()
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("must be a valid GUID");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$")
            .WithMessage("must be a 3-letter ISO code");
    }
}


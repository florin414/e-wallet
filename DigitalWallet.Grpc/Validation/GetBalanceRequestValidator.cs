using FluentValidation;

namespace DigitalWallet.Grpc.Validation;

public sealed class GetBalanceRequestValidator : AbstractValidator<GetBalanceRequest>
{
    public GetBalanceRequestValidator()
    {
        RuleFor(x => x.WalletId)
            .NotEmpty()
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("must be a valid GUID");
    }
}


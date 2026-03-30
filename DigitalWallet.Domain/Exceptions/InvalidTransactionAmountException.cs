namespace DigitalWallet.Domain.Exceptions;

public class InvalidTransactionAmountException(decimal amount)
    : WalletDomainException(
        $"Transaction amount must be strictly greater than zero. Invalid amount received: {amount}.");
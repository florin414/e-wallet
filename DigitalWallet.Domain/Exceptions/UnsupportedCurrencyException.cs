namespace DigitalWallet.Domain.Exceptions;

public class UnsupportedCurrencyException(string currency)
    : WalletDomainException($"Currency '{currency}' is not supported by our system.");
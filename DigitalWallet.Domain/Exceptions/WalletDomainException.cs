namespace DigitalWallet.Domain.Exceptions;

public abstract class WalletDomainException(string message) : Exception(message);
namespace DigitalWallet.Domain.Exceptions;

public class InsufficientFundsException(string walletId, decimal availableBalance, decimal attemptedAmount)
    : WalletDomainException(
        $"Transaction refused for wallet '{walletId}'. Insufficient funds. Available: {availableBalance}, Attempted: {attemptedAmount}.");
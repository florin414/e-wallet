namespace DigitalWallet.Domain.Exceptions;

public class InsufficientFundsException(WalletId walletId, decimal availableBalance, decimal attemptedAmount)
    : WalletDomainException(
        $"Transaction refused for wallet '{walletId}'. Insufficient funds. Available: {availableBalance}, Attempted: {attemptedAmount}.");
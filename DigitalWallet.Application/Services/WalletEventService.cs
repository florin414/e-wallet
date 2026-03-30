using DigitalWallet.Domain;
using DigitalWallet.Domain.Exceptions;

namespace DigitalWallet.Application.Services;

public class WalletEventService
{
    public static Events.WalletCreated Create(string walletId, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new UnsupportedCurrencyException(currency);
        return new Events.WalletCreated(walletId, currency);
    }

    public static Events.FundsDeposited Deposit(decimal balance, string walletId, decimal amount)
    {
        if (amount <= 0) throw new InvalidTransactionAmountException(amount);
        return new Events.FundsDeposited(walletId, amount);
    }

    public static Events.FundsWithdrawn Withdraw(decimal balance, string walletId, decimal amount)
    {
        if (amount <= 0) throw new InvalidTransactionAmountException(amount);
        if (balance < amount) throw new InsufficientFundsException(walletId, balance, amount);
        return new Events.FundsWithdrawn(walletId, amount);
    }
}
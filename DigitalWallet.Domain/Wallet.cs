using DigitalWallet.Domain.Exceptions;

namespace DigitalWallet.Domain;

public class Wallet
{
    public string Id { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public int Version { get; set; } 
    
    public void Apply(Events.WalletCreated e) { Id = e.WalletId; Currency = e.Currency; Balance = 0; }
    public void Apply(Events.FundsDeposited e) { Balance += e.Amount; }
    public void Apply(Events.FundsWithdrawn e) { Balance -= e.Amount; }
    
    public static Events.WalletCreated Create(string walletId, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new UnsupportedCurrencyException(currency);
        return new Events.WalletCreated(walletId, currency);
    }

    public Events.FundsDeposited Deposit(string walletId, decimal amount)
    {
        if (amount <= 0) throw new InvalidTransactionAmountException(amount);
        return new Events.FundsDeposited(walletId, amount);
    }

    public Events.FundsWithdrawn Withdraw(string walletId, decimal amount)
    {
        if (amount <= 0) throw new InvalidTransactionAmountException(amount);
        if (Balance < amount) throw new InsufficientFundsException(walletId, Balance, amount);
        return new Events.FundsWithdrawn(walletId, amount);
    }
}

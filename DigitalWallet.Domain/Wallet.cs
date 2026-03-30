namespace DigitalWallet.Domain;

public class Wallet
{
    public string Id { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    
    public void Apply(Events.WalletCreated e) 
    { 
        Id = e.WalletId; 
        Currency = e.Currency; 
        Balance = 0;
    }
    
    public void Apply(Events.FundsDeposited e) 
    { 
        Balance += e.Amount;
    }
    
    public void Apply(Events.FundsWithdrawn e) 
    { 
        Balance -= e.Amount;
    }
}

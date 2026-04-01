using System.Text.Json.Serialization;
using DigitalWallet.Domain.Exceptions;
using JasperFx.Events;
using StronglyTypedIds;

namespace DigitalWallet.Domain;

[StronglyTypedId(Template.Guid)]
public readonly partial struct WalletId;

public class Wallet 
{
    [JsonInclude] public WalletId Id { get; private set; } 
    [JsonInclude] public string Currency { get; private set; } = string.Empty;
    [JsonInclude] public decimal Balance { get; private set; }
    
    public static Wallet Create(IEvent<Events.WalletCreated> @event)
    {
        if (string.IsNullOrWhiteSpace(@event.Data.Currency) || @event.Data.Currency.Length != 3)
            throw new UnsupportedCurrencyException(@event.Data.Currency);
 
        return new Wallet
        {
            Id = @event.Data.WalletId, Currency = @event.Data.Currency, Balance = 0
        };
    }
    
    public void Apply(Events.WalletCreated @event) 
    { 
        Id = @event.WalletId; 
        Currency = @event.Currency; 
        Balance = 0;
    }
    
    public void Apply(Events.FundsDeposited @event) 
    { 
        Balance += @event.Amount;
    }
    
    public void Apply(Events.FundsWithdrawn @event) 
    { 
        Balance -= @event.Amount;
    }
}

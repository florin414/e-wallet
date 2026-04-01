using DigitalWallet.Domain;

namespace DigitalWallet.Infrastructure;

public class WalletDocument
{
    public WalletId Id { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
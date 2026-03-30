namespace DigitalWallet.Infrastructure;

public class WalletDocument 
{
    public string Id { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
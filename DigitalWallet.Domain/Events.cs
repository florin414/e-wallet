namespace DigitalWallet.Domain;

public static class Events
{
    public record WalletCreated(string WalletId, string Currency);
    public record FundsDeposited(string WalletId, decimal Amount);
    public record FundsWithdrawn(string WalletId, decimal Amount);
}
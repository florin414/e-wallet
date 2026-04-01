namespace DigitalWallet.Domain;

public static class Events
{
    public record WalletCreated(WalletId WalletId, string Currency);
    public record FundsDeposited(WalletId WalletId, decimal Amount);
    public record FundsWithdrawn(WalletId WalletId, decimal Amount);
}
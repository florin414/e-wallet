namespace DigitalWallet.Application;

public static class Commands
{
    public record CreateWallet(string WalletId, string Currency);
    public record DepositFunds(string WalletId, decimal Amount);
    public record WithdrawFunds(string WalletId, decimal Amount);
}
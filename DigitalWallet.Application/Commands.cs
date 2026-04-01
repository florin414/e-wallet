using DigitalWallet.Domain;

namespace DigitalWallet.Application;

public static class Commands
{
    public record CreateWallet(WalletId WalletId, string Currency);
    public record DepositFunds(WalletId WalletId, decimal Amount);
    public record WithdrawFunds(WalletId WalletId, decimal Amount);
}
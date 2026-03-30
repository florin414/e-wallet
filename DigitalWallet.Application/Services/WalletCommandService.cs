using DigitalWallet.Domain;
using Marten;

namespace DigitalWallet.Application.Services;

public class WalletCommandService(IDocumentSession session)
{
    public async Task HandleCreate(Commands.CreateWallet cmd, CancellationToken ct)
    {
        var @event = Wallet.Create(cmd.WalletId, cmd.Currency);
        session.Events.StartStream<Wallet>(cmd.WalletId, @event);
        await session.SaveChangesAsync(ct);
    }

    public async Task HandleDeposit(Commands.DepositFunds cmd, CancellationToken ct)
    {
        var wallet = await session.Events.AggregateStreamAsync<Wallet>(cmd.WalletId, token: ct)
            ?? throw new InvalidOperationException($"Wallet '{cmd.WalletId}' not found.");
        var @event = wallet.Deposit(cmd.WalletId, cmd.Amount);
        session.Events.Append(cmd.WalletId, wallet.Version, @event);
        await session.SaveChangesAsync(ct);
    }

    public async Task HandleWithdraw(Commands.WithdrawFunds cmd, CancellationToken ct)
    {
        var wallet = await session.Events.AggregateStreamAsync<Wallet>(cmd.WalletId, token: ct)
            ?? throw new InvalidOperationException($"Wallet '{cmd.WalletId}' not found.");
        var @event = wallet.Withdraw(cmd.WalletId, cmd.Amount);
        session.Events.Append(cmd.WalletId, wallet.Version, @event);
        await session.SaveChangesAsync(ct);
    }
}

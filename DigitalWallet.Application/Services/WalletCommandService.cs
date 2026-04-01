using DigitalWallet.Domain;
using Marten;

namespace DigitalWallet.Application.Services;

public class WalletCommandService(IDocumentSession session)
{
    public async Task HandleCreateAsync(Commands.CreateWallet cmd, CancellationToken ct)
    {
        var @event = new Events.WalletCreated(cmd.WalletId, cmd.Currency);
        session.Events.StartStream<Wallet>(cmd.WalletId.Value, @event);
        await session.SaveChangesAsync(ct);
    }

    public async Task HandleDepositAsync(Commands.DepositFunds cmd, CancellationToken ct)
    {
        var stream = await session.Events.FetchForWriting<Wallet>(cmd.WalletId.Value, cancellation: ct);
        var wallet = stream.Aggregate ?? throw new InvalidOperationException($"Wallet '{cmd.WalletId}' not found.");
        var @event = WalletEventService.Deposit(wallet.Balance, cmd.WalletId, cmd.Amount);
        stream.AppendOne(@event);
        await session.SaveChangesAsync(ct);
    }

    public async Task HandleWithdrawAsync(Commands.WithdrawFunds cmd, CancellationToken ct)
    {
        var stream = await session.Events.FetchForWriting<Wallet>(cmd.WalletId.Value, cancellation: ct);
        var wallet = stream.Aggregate ?? throw new InvalidOperationException($"Wallet '{cmd.WalletId}' not found.");
        var @event = WalletEventService.Withdraw(wallet.Balance, cmd.WalletId, cmd.Amount);
        stream.AppendOne(@event);
        await session.SaveChangesAsync(ct);
    }
}

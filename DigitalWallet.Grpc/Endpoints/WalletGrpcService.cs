using DigitalWallet.Application;
using DigitalWallet.Application.Services;
using DigitalWallet.Infrastructure;
using Grpc.Core;
using Marten;

namespace DigitalWallet.Grpc.Endpoints;

public class WalletGrpcService(
    WalletCommandService commandService,
    IQuerySession querySession)
    : WalletService.WalletServiceBase
{
    public override async Task<WalletResponse> CreateWallet(CreateWalletRequest request, ServerCallContext context)
    {
        var command = new Commands.CreateWallet(request.WalletId, request.Currency);
        await commandService.HandleCreate(command, context.CancellationToken);

        return new WalletResponse { Success = true, Message = "Wallet created successfully." };
    }

    public override async Task<WalletResponse> DepositFunds(DepositRequest request, ServerCallContext context)
    {
        var command = new Commands.DepositFunds(request.WalletId, (decimal)request.Amount);
        await commandService.HandleDeposit(command, context.CancellationToken);

        return new WalletResponse { Success = true, Message = "Funds deposited successfully." };
    }

    public override async Task<GetBalanceResponse> GetWalletBalance(GetBalanceRequest request, ServerCallContext context)
    {
        var document = await querySession.LoadAsync<WalletDocument>(request.WalletId, context.CancellationToken);

        if (document == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Wallet '{request.WalletId}' was not found."));
        }

        return new GetBalanceResponse
        {
            WalletId = document.Id,
            Currency = document.Currency,
            Balance = (double)document.Balance
        };
    }
}

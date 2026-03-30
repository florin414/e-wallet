using DigitalWallet.Application;
using DigitalWallet.Application.Services;
using DigitalWallet.Infrastructure.ElasticSearch;
using Elastic.Clients.Elasticsearch;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace DigitalWallet.Grpc.Endpoints;

public class WalletGrpcService(
    WalletCommandService commandService,
    ElasticsearchClient elasticClient,
    IOptions<ElasticSearchOptions> elasticOptions)
    : WalletService.WalletServiceBase
{
    private readonly string _walletsIndexName = elasticOptions.Value.WalletsIndexName;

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
        var walletResponse = await elasticClient.GetAsync<WalletElasticDocument>(
            _walletsIndexName,
            request.WalletId,
            context.CancellationToken);

        var document = walletResponse.Source;

        if (!walletResponse.Found || document is null)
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

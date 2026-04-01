using DigitalWallet.Application;
using DigitalWallet.Application.Services;
using DigitalWallet.Domain;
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
        var walletId = new WalletId(Guid.Parse(request.WalletId));
        var currency = request.Currency.Trim().ToUpperInvariant();

        var command = new Commands.CreateWallet(walletId, currency);
        await commandService.HandleCreateAsync(command, context.CancellationToken);

        return new WalletResponse { Success = true, Message = "Wallet created successfully." };
    }

    public override async Task<WalletResponse> DepositFunds(DepositRequest request, ServerCallContext context)
    {
        var walletId = new WalletId(Guid.Parse(request.WalletId));
        var amount = (decimal)request.Amount;

        var command = new Commands.DepositFunds(walletId, amount);
        await commandService.HandleDepositAsync(command, context.CancellationToken);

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

using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DigitalWallet.Infrastructure.ElasticSearch;

public class WalletElasticIndexInitializer(
    ElasticsearchClient elasticClient,
    IOptions<ElasticSearchOptions> options,
    ILogger<WalletElasticIndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var indexName = options.Value.WalletsIndexName;

        var existsResponse = await elasticClient.Indices.ExistsAsync(indexName, cancellationToken);
        if (existsResponse.Exists)
            return;

        var createResponse = await elasticClient.Indices.CreateAsync(indexName, cancellationToken);
        if (!createResponse.IsValidResponse)
        {
            throw new InvalidOperationException(
                $"Failed to create Elasticsearch index '{indexName}': {createResponse.ElasticsearchServerError?.Error?.Reason}");
        }

        logger.LogInformation("Created Elasticsearch index {IndexName}", indexName);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}


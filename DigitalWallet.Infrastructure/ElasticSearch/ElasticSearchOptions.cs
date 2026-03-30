namespace DigitalWallet.Infrastructure.ElasticSearch;

public class ElasticSearchOptions
{
    public const string SectionName = "ElasticSearch";
    public const string UrlKey = nameof(Url);
    public const string WalletsIndexNameKey = nameof(WalletsIndexName);

    private const string DefaultUrl = "http://localhost:9200";
    private const string DefaultWalletsIndexName = "wallets";

    public string Url { get; set; } = DefaultUrl;
    public string WalletsIndexName { get; set; } = DefaultWalletsIndexName;
}


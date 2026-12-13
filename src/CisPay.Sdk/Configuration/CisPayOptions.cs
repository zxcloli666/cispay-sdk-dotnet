namespace CisPay.Sdk.Configuration;

public sealed class CisPayOptions
{
    public const string DefaultBaseUrl = "https://api.cispay.app";

    public const string SectionName = "CisPay";

    public Uri BaseUrl { get; set; } = new(DefaultBaseUrl);

    public Guid ShopId { get; set; }

    public string ApiKey { get; set; } = string.Empty;

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}

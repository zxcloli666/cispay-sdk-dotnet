using System.Security.Cryptography;
using System.Text;
using CisPay.Sdk.Configuration;

namespace CisPay.Sdk.IntegrationTests;

public sealed class SandboxFixture
{
    public SandboxFixture()
    {
        var rawShopId = Environment.GetEnvironmentVariable("CISPAY_SHOP_ID");
        if (string.IsNullOrWhiteSpace(rawShopId) || !Guid.TryParse(rawShopId, out var shopId) || shopId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Environment variable CISPAY_SHOP_ID must be set to a valid non-empty GUID.");
        }

        var apiKey = Environment.GetEnvironmentVariable("CISPAY_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Environment variable CISPAY_API_KEY must be set.");
        }

        var rawBaseUrl = Environment.GetEnvironmentVariable("CISPAY_BASE_URL");
        if (!string.IsNullOrWhiteSpace(rawBaseUrl))
        {
            if (!Uri.TryCreate(rawBaseUrl, UriKind.Absolute, out var parsedBaseUrl))
            {
                throw new InvalidOperationException(
                    "Environment variable CISPAY_BASE_URL must be a valid absolute URI when provided.");
            }

            BaseUrl = parsedBaseUrl;
        }
        else
        {
            BaseUrl = new Uri(CisPayOptions.DefaultBaseUrl, UriKind.Absolute);
        }

        ShopId = shopId;
        ApiKey = apiKey;
    }

    public Uri BaseUrl { get; }

    public Guid ShopId { get; }

    public string ApiKey { get; }

    public CisPayClient CreateClient()
    {
        return new CisPayClient(new CisPayOptions
        {
            BaseUrl = BaseUrl,
            ShopId = ShopId,
            ApiKey = ApiKey,
            Timeout = TimeSpan.FromSeconds(30)
        });
    }

    public CisPayClient CreateInvalidAuthClient()
    {
        return new CisPayClient(new CisPayOptions
        {
            BaseUrl = BaseUrl,
            ShopId = ShopId,
            ApiKey = "cis_sec_invalid_key_0000000000000000",
            Timeout = TimeSpan.FromSeconds(15)
        });
    }

    public static string UniqueOrderId() => $"sdk-it-{Guid.NewGuid():N}";

    public string SignBody(string rawBody)
    {
        var keyBytes = Encoding.UTF8.GetBytes(ApiKey);
        var bodyBytes = Encoding.UTF8.GetBytes(rawBody);
        var hash = HMACSHA256.HashData(keyBytes, bodyBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

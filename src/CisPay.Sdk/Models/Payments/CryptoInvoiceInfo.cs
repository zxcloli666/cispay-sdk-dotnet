using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record CryptoInvoiceInfo
{
    [JsonPropertyName("chain")]
    public string Chain { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("address")]
    public string Address { get; init; } = string.Empty;

    [JsonPropertyName("asset")]
    public string Asset { get; init; } = "USDT";

    [JsonPropertyName("amount")]
    public string Amount { get; init; } = string.Empty;

    [JsonPropertyName("usd_amount")]
    public string? UsdAmount { get; init; }

    [JsonPropertyName("rate_usd")]
    public string? RateUsd { get; init; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset ExpiresAt { get; init; }
}

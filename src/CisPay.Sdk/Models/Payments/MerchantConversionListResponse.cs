using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantConversionListResponse
{
    [JsonPropertyName("items")]
    public IReadOnlyList<MerchantConversionItem> Items { get; init; } = [];

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    [JsonPropertyName("offset")]
    public int Offset { get; init; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; init; }
}

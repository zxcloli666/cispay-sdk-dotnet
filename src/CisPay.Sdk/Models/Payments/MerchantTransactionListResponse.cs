using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantTransactionListResponse
{
    [JsonPropertyName("items")]
    public IReadOnlyList<MerchantTransactionItem> Items { get; init; } = [];

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    [JsonPropertyName("offset")]
    public int Offset { get; init; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; init; }
}

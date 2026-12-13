using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionListResponse
{
    [JsonPropertyName("items")]
    public IReadOnlyList<SubscriptionResponse> Items { get; init; } = [];

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    [JsonPropertyName("offset")]
    public int Offset { get; init; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; init; }
}

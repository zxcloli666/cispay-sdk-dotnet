using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionUpdateRequest
{
    [JsonPropertyName("amount")]
    public long? Amount { get; init; }

    [JsonPropertyName("interval_days")]
    public int? IntervalDays { get; init; }

    [JsonPropertyName("subscription_purpose")]
    public string? SubscriptionPurpose { get; init; }
}

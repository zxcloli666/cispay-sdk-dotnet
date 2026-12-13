using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionChargeItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("status")]
    public PublicTransactionStatus Status { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("charged_amount")]
    public long ChargedAmount { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("paid_at")]
    public DateTimeOffset? PaidAt { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}

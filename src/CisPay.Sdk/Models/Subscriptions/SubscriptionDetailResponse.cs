using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionDetailResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("ended_reason")]
    public string? EndedReason { get; init; }

    [JsonPropertyName("ended_at")]
    public DateTimeOffset? EndedAt { get; init; }

    [JsonPropertyName("status")]
    public SubscriptionStatus Status { get; init; }

    [JsonPropertyName("payment_method")]
    public PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    [JsonPropertyName("interval_days")]
    public int IntervalDays { get; init; }

    [JsonPropertyName("subscription_purpose")]
    public string SubscriptionPurpose { get; init; } = string.Empty;

    [JsonPropertyName("customer_id")]
    public string CustomerId { get; init; } = string.Empty;

    [JsonPropertyName("retry_count")]
    public int RetryCount { get; init; }

    [JsonPropertyName("next_charge_at")]
    public DateTimeOffset? NextChargeAt { get; init; }

    [JsonPropertyName("last_charge_at")]
    public DateTimeOffset? LastChargeAt { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("payment_url")]
    public string? PaymentUrl { get; init; }

    [JsonPropertyName("charges")]
    public IReadOnlyList<SubscriptionChargeItem> Charges { get; init; } = [];
}

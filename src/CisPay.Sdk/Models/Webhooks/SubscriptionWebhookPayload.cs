using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Webhooks;

public sealed record SubscriptionWebhookPayload
{
    [JsonPropertyName("event")]
    public string Event { get; init; } = string.Empty;

    [JsonPropertyName("object")]
    public string Object { get; init; } = string.Empty;

    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("store_id")]
    public Guid StoreId { get; init; }

    [JsonPropertyName("customer_id")]
    public string CustomerId { get; init; } = string.Empty;

    [JsonPropertyName("payment_method")]
    public PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("status")]
    public SubscriptionStatus Status { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    [JsonPropertyName("interval_days")]
    public int IntervalDays { get; init; }

    [JsonPropertyName("subscription_purpose")]
    public string SubscriptionPurpose { get; init; } = string.Empty;

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("initiated_by")]
    public string? InitiatedBy { get; init; }

    [JsonPropertyName("ended_at")]
    public DateTimeOffset? EndedAt { get; init; }

    [JsonPropertyName("next_charge_at")]
    public DateTimeOffset? NextChargeAt { get; init; }

    [JsonPropertyName("last_charge_at")]
    public DateTimeOffset? LastChargeAt { get; init; }

    [JsonPropertyName("occurred_at")]
    public DateTimeOffset OccurredAt { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; init; }
}

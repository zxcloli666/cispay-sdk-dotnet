using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Webhooks;

public sealed record PaymentWebhookPayload
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("store_id")]
    public Guid StoreId { get; init; }

    [JsonPropertyName("order_id")]
    public string OrderId { get; init; } = string.Empty;

    [JsonPropertyName("payment_method")]
    public PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("status")]
    public PublicTransactionStatus Status { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    [JsonPropertyName("charged_amount")]
    public long ChargedAmount { get; init; }

    [JsonPropertyName("merchant_revenue")]
    public long MerchantRevenue { get; init; }

    [JsonPropertyName("is_sandbox")]
    public bool IsSandbox { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("payload")]
    public string? Payload { get; init; }

    [JsonPropertyName("subscription_id")]
    public Guid? SubscriptionId { get; init; }

    [JsonPropertyName("paid_at")]
    public DateTimeOffset? PaidAt { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; init; }
}

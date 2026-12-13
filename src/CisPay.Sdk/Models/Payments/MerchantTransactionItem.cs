using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantTransactionItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("order_id")]
    public string OrderId { get; init; } = string.Empty;

    [JsonPropertyName("payment_method")]
    public PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("status")]
    public PublicTransactionStatus Status { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("charged_amount")]
    public long ChargedAmount { get; init; }

    [JsonPropertyName("merchant_revenue")]
    public long MerchantRevenue { get; init; }

    [JsonPropertyName("partial_refund_amount")]
    public long PartialRefundAmount { get; init; }

    [JsonPropertyName("customer_id")]
    public string? CustomerId { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("is_sandbox")]
    public bool IsSandbox { get; init; }

    [JsonPropertyName("paid_at")]
    public DateTimeOffset? PaidAt { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}

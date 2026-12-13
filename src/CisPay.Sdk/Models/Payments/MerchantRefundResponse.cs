using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantRefundResponse
{
    [JsonPropertyName("transaction_id")]
    public Guid TransactionId { get; init; }

    [JsonPropertyName("status")]
    public PublicTransactionStatus Status { get; init; }

    [JsonPropertyName("refund_status")]
    public string? RefundStatus { get; init; }
}

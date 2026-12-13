using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record PaymentMethodCapability
{
    [JsonPropertyName("payment_method")]
    public PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("system_fee_percent")]
    public int SystemFeePercent { get; init; }

    [JsonPropertyName("customer_fee_share_percent")]
    public int CustomerFeeSharePercent { get; init; }
}

using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record StoreCapabilitiesResponse
{
    [JsonPropertyName("store_id")]
    public Guid StoreId { get; init; }

    [JsonPropertyName("store_name")]
    public string StoreName { get; init; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("payment_methods")]
    public IReadOnlyList<PaymentMethodCapability> PaymentMethods { get; init; } = [];

    [JsonPropertyName("direct_sbp_enabled")]
    public bool DirectSbpEnabled { get; init; }
}

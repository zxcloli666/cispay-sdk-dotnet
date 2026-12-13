using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.WhiteLabel;

public sealed record DirectSbpPaymentCreateRequest
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "RUB";

    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("customer_ip")]
    public required string CustomerIp { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("payload")]
    public string? Payload { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("merchant_url")]
    public string? MerchantUrl { get; init; }

    [JsonPropertyName("redirect_success_url")]
    public string? RedirectSuccessUrl { get; init; }

    [JsonPropertyName("redirect_fail_url")]
    public string? RedirectFailUrl { get; init; }
}

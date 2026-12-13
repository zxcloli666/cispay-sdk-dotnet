using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionCreateRequest
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "RUB";

    [JsonPropertyName("interval_days")]
    public required int IntervalDays { get; init; }

    [JsonPropertyName("payment_method")]
    public required PaymentMethod PaymentMethod { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("subscription_purpose")]
    public required string SubscriptionPurpose { get; init; }

    [JsonPropertyName("redirect_success_url")]
    public string? RedirectSuccessUrl { get; init; }

    [JsonPropertyName("redirect_fail_url")]
    public string? RedirectFailUrl { get; init; }
}

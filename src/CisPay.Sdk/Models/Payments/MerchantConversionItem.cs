using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantConversionItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("converted_at")]
    public DateTimeOffset ConvertedAt { get; init; }

    [JsonPropertyName("period_end")]
    public DateTimeOffset PeriodEnd { get; init; }

    [JsonPropertyName("payment_method")]
    public string? PaymentMethod { get; init; }

    [JsonPropertyName("amount_rub_kopecks")]
    public long AmountRubKopecks { get; init; }

    [JsonPropertyName("amount_usd_cents")]
    public long AmountUsdCents { get; init; }

    [JsonPropertyName("rub_per_usd")]
    public string RubPerUsd { get; init; } = string.Empty;

    [JsonPropertyName("related_transaction_id")]
    public Guid? RelatedTransactionId { get; init; }
}

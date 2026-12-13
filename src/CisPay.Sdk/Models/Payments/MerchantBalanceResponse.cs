using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantBalanceResponse
{
    [JsonPropertyName("pending_conversion_rub_kopecks")]
    public long PendingConversionRubKopecks { get; init; }

    [JsonPropertyName("available_usd_cents")]
    public long AvailableUsdCents { get; init; }

    [JsonPropertyName("pending_payouts_usd_cents")]
    public long PendingPayoutsUsdCents { get; init; }
}

using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantPayoutResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("method")]
    public PayoutMethod Method { get; init; }

    [JsonPropertyName("amount_usd_cents")]
    public long AmountUsdCents { get; init; }

    [JsonPropertyName("rub_amount_kopecks")]
    public long? RubAmountKopecks { get; init; }

    [JsonPropertyName("wallet_address")]
    public string WalletAddress { get; init; } = string.Empty;

    [JsonPropertyName("network")]
    public PayoutNetwork Network { get; init; }

    [JsonPropertyName("status")]
    public PayoutStatus Status { get; init; }

    [JsonPropertyName("remaining_balance_usd_cents")]
    public long? RemainingBalanceUsdCents { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}

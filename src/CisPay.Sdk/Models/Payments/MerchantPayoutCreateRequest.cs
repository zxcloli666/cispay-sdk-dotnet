using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record MerchantPayoutCreateRequest
{
    [JsonPropertyName("method")]
    public PayoutMethod Method { get; init; } = PayoutMethod.Crypto;

    [JsonPropertyName("amount_usd_cents")]
    public long? AmountUsdCents { get; init; }

    [JsonPropertyName("amount_rub_kopecks")]
    public long? AmountRubKopecks { get; init; }

    [JsonPropertyName("withdraw_all")]
    public bool WithdrawAll { get; init; }

    [JsonPropertyName("wallet_address")]
    public string? WalletAddress { get; init; }

    [JsonPropertyName("network")]
    public PayoutNetwork? Network { get; init; }

    [JsonPropertyName("card_id")]
    public Guid? CardId { get; init; }

    [JsonPropertyName("pan")]
    public string? Pan { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("fio")]
    public string? Fio { get; init; }
}

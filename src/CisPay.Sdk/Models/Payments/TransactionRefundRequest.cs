using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record TransactionRefundRequest
{
    [JsonPropertyName("confirm_amount")]
    public required long ConfirmAmount { get; init; }

    [JsonPropertyName("amount")]
    public long? Amount { get; init; }
}

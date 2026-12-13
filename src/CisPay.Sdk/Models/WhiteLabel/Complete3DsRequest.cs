using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.WhiteLabel;

public sealed record Complete3DsRequest
{
    [JsonPropertyName("gateway_session_id")]
    public required string GatewaySessionId { get; init; }

    [JsonPropertyName("three_ds_method_data")]
    public required string ThreeDsMethodData { get; init; }

    [JsonPropertyName("bank_operation_id")]
    public string? BankOperationId { get; init; }
}

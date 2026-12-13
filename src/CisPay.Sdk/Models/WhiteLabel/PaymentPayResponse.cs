using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.WhiteLabel;

public sealed record PaymentPayResponse
{
    [JsonPropertyName("status")]
    public CardPayStepStatus Status { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("action")]
    public string? Action { get; init; }

    [JsonPropertyName("pa_req")]
    public string? PaReq { get; init; }

    [JsonPropertyName("term_url")]
    public string? TermUrl { get; init; }

    [JsonPropertyName("md")]
    public string? Md { get; init; }

    [JsonPropertyName("hidden_request_1_url")]
    public string? HiddenRequest1Url { get; init; }

    [JsonPropertyName("hidden_request_2_url")]
    public string? HiddenRequest2Url { get; init; }

    [JsonPropertyName("three_ds_method_data")]
    public string? ThreeDsMethodData { get; init; }

    [JsonPropertyName("gateway_session_id")]
    public string? GatewaySessionId { get; init; }

    [JsonPropertyName("bank_operation_id")]
    public string? BankOperationId { get; init; }

    [JsonPropertyName("creq")]
    public string? Creq { get; init; }

    [JsonPropertyName("three_ds_session_data")]
    public string? ThreeDsSessionData { get; init; }
}

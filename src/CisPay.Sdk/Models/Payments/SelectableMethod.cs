using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record SelectableMethod
{
    [JsonPropertyName("method")]
    public string Method { get; init; } = string.Empty;

    [JsonPropertyName("available")]
    public bool Available { get; init; } = true;

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}

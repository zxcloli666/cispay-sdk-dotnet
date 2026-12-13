using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Payments;

public sealed record CryptoNetworkInfo
{
    [JsonPropertyName("chain")]
    public string Chain { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("assets")]
    public IReadOnlyList<string> Assets { get; init; } = [];
}

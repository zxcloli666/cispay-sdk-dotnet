using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.WhiteLabel;

public sealed record BundleVersionResponse
{
    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;

    [JsonPropertyName("released_at")]
    public long ReleasedAt { get; init; }

    [JsonPropertyName("previous_valid_until")]
    public long? PreviousValidUntil { get; init; }

    [JsonPropertyName("next_release_at")]
    public long? NextReleaseAt { get; init; }
}

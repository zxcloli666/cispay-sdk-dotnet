namespace CisPay.Sdk.Models.WhiteLabel;

public sealed record CardDirectBundleResponse
{
    public string ScriptContent { get; init; } = string.Empty;

    public string? BundleVersion { get; init; }

    public long? ReleasedAt { get; init; }

    public string? Expires { get; init; }
}

namespace CisPay.Sdk.Models.Payments;

public sealed record ConversionListQuery
{
    public int? Limit { get; init; }

    public int? Offset { get; init; }

    public DateTimeOffset? DateFrom { get; init; }

    public DateTimeOffset? DateTo { get; init; }
}

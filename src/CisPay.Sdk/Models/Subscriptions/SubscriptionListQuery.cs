using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Subscriptions;

public sealed record SubscriptionListQuery
{
    public int? Limit { get; init; }

    public int? Offset { get; init; }

    public SubscriptionStatus? Status { get; init; }
}

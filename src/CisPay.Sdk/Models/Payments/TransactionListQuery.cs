using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record TransactionListQuery
{
    public int? Limit { get; init; }

    public int? Offset { get; init; }

    public PublicTransactionStatus? Status { get; init; }
}

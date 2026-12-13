using CisPay.Sdk.Compatibility;

namespace CisPay.Sdk.Models.Payments;

public sealed record PaymentStatusQuery
{
    public Guid? Id { get; init; }

    public string? OrderId { get; init; }

    public static PaymentStatusQuery ById(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Transaction ID cannot be empty.", nameof(id));
        }

        return new PaymentStatusQuery { Id = id };
    }

    public static PaymentStatusQuery ByOrderId(string orderId)
    {
        Guard.NotNullOrWhiteSpace(orderId);
        return new PaymentStatusQuery { OrderId = orderId };
    }
}

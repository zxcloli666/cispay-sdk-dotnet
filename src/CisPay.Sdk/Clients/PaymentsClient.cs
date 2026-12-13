using System.Globalization;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Payments;
using CisPay.Sdk.Transport;

namespace CisPay.Sdk.Clients;

public sealed class PaymentsClient : IPaymentsClient
{
    private readonly ICisPayTransport _transport;

    public PaymentsClient(ICisPayTransport transport)
    {
        Guard.NotNull(transport);
        _transport = transport;
    }

    public Task<PaymentResponse> CreatePaymentAsync(
        PaymentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<PaymentCreateRequest, PaymentResponse>("payments", request, cancellationToken);
    }

    public Task<PaymentStatusResponse> GetPaymentStatusAsync(
        PaymentStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(query);

        var parameters = new List<string>(2);
        if (query.Id is { } id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Transaction ID cannot be empty.", nameof(query));
            }

            parameters.Add($"id={Uri.EscapeDataString(id.ToString("D"))}");
        }

        if (!string.IsNullOrWhiteSpace(query.OrderId))
        {
            parameters.Add($"order_id={Uri.EscapeDataString(query.OrderId)}");
        }

        if (parameters.Count == 0)
        {
            throw new ArgumentException(
                "Either Id or OrderId must be provided to query payment status.",
                nameof(query));
        }

        var path = $"payments/status?{string.Join("&", parameters)}";
        return _transport.GetAsync<PaymentStatusResponse>(path, cancellationToken);
    }

    public Task<PaymentStatusResponse> GetPaymentStatusByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Transaction ID cannot be empty.", nameof(id));
        }

        return GetPaymentStatusAsync(PaymentStatusQuery.ById(id), cancellationToken);
    }

    public Task<PaymentStatusResponse> GetPaymentStatusByOrderIdAsync(
        string orderId,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNullOrWhiteSpace(orderId);
        return GetPaymentStatusAsync(PaymentStatusQuery.ByOrderId(orderId), cancellationToken);
    }

    public Task<MerchantRefundResponse> RefundPaymentAsync(
        Guid transactionId,
        TransactionRefundRequest request,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
        {
            throw new ArgumentException("Transaction ID cannot be empty.", nameof(transactionId));
        }

        Guard.NotNull(request);
        var path = $"payments/refund?id={Uri.EscapeDataString(transactionId.ToString("D"))}";
        return _transport.PostAsync<TransactionRefundRequest, MerchantRefundResponse>(path, request, cancellationToken);
    }

    public Task<MerchantTransactionListResponse> ListTransactionsAsync(
        TransactionListQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var path = BuildTransactionsPath(query);
        return _transport.GetAsync<MerchantTransactionListResponse>(path, cancellationToken);
    }

    public Task<MerchantBalanceResponse> GetBalanceAsync(CancellationToken cancellationToken = default)
    {
        return _transport.GetAsync<MerchantBalanceResponse>("balance", cancellationToken);
    }

    public Task<MerchantConversionListResponse> ListConversionsAsync(
        ConversionListQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var path = BuildConversionsPath(query);
        return _transport.GetAsync<MerchantConversionListResponse>(path, cancellationToken);
    }

    public Task<MerchantPayoutResponse> CreatePayoutAsync(
        MerchantPayoutCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<MerchantPayoutCreateRequest, MerchantPayoutResponse>(
            "payouts",
            request,
            cancellationToken);
    }

    public Task<MerchantPayoutResponse> GetPayoutAsync(
        Guid payoutId,
        CancellationToken cancellationToken = default)
    {
        if (payoutId == Guid.Empty)
        {
            throw new ArgumentException("Payout ID cannot be empty.", nameof(payoutId));
        }

        var path = $"payouts/{Uri.EscapeDataString(payoutId.ToString("D"))}";
        return _transport.GetAsync<MerchantPayoutResponse>(path, cancellationToken);
    }

    public Task<StoreCapabilitiesResponse> GetStoreCapabilitiesAsync(CancellationToken cancellationToken = default)
    {
        return _transport.GetAsync<StoreCapabilitiesResponse>("store/capabilities", cancellationToken);
    }

    private static string BuildTransactionsPath(TransactionListQuery? query)
    {
        if (query is null)
        {
            return "transactions";
        }

        var parameters = new List<string>(3);
        if (query.Limit is { } limit)
        {
            parameters.Add($"limit={Uri.EscapeDataString(limit.ToString(CultureInfo.InvariantCulture))}");
        }

        if (query.Offset is { } offset)
        {
            parameters.Add($"offset={Uri.EscapeDataString(offset.ToString(CultureInfo.InvariantCulture))}");
        }

        if (query.Status is { } status)
        {
            parameters.Add($"status={Uri.EscapeDataString(FormatTransactionStatus(status))}");
        }

        return parameters.Count == 0 ? "transactions" : $"transactions?{string.Join("&", parameters)}";
    }

    private static string BuildConversionsPath(ConversionListQuery? query)
    {
        if (query is null)
        {
            return "conversions";
        }

        var parameters = new List<string>(4);
        if (query.Limit is { } limit)
        {
            parameters.Add($"limit={Uri.EscapeDataString(limit.ToString(CultureInfo.InvariantCulture))}");
        }

        if (query.Offset is { } offset)
        {
            parameters.Add($"offset={Uri.EscapeDataString(offset.ToString(CultureInfo.InvariantCulture))}");
        }

        if (query.DateFrom is { } dateFrom)
        {
            parameters.Add($"date_from={Uri.EscapeDataString(dateFrom.ToString("O", CultureInfo.InvariantCulture))}");
        }

        if (query.DateTo is { } dateTo)
        {
            parameters.Add($"date_to={Uri.EscapeDataString(dateTo.ToString("O", CultureInfo.InvariantCulture))}");
        }

        return parameters.Count == 0 ? "conversions" : $"conversions?{string.Join("&", parameters)}";
    }

    private static string FormatTransactionStatus(PublicTransactionStatus status) => status switch
    {
        PublicTransactionStatus.Pending => "PENDING",
        PublicTransactionStatus.Paid => "PAID",
        PublicTransactionStatus.Failed => "FAILED",
        PublicTransactionStatus.Expired => "EXPIRED",
        PublicTransactionStatus.Refunded => "REFUNDED",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unsupported transaction status.")
    };
}

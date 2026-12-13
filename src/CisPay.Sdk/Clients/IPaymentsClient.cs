using CisPay.Sdk.Models.Payments;

namespace CisPay.Sdk.Clients;

public interface IPaymentsClient
{
    Task<PaymentResponse> CreatePaymentAsync(
        PaymentCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<PaymentStatusResponse> GetPaymentStatusAsync(
        PaymentStatusQuery query,
        CancellationToken cancellationToken = default);

    Task<PaymentStatusResponse> GetPaymentStatusByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PaymentStatusResponse> GetPaymentStatusByOrderIdAsync(
        string orderId,
        CancellationToken cancellationToken = default);

    Task<MerchantRefundResponse> RefundPaymentAsync(
        Guid transactionId,
        TransactionRefundRequest request,
        CancellationToken cancellationToken = default);

    Task<MerchantTransactionListResponse> ListTransactionsAsync(
        TransactionListQuery? query = null,
        CancellationToken cancellationToken = default);

    Task<MerchantBalanceResponse> GetBalanceAsync(CancellationToken cancellationToken = default);

    Task<MerchantConversionListResponse> ListConversionsAsync(
        ConversionListQuery? query = null,
        CancellationToken cancellationToken = default);

    Task<MerchantPayoutResponse> CreatePayoutAsync(
        MerchantPayoutCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<MerchantPayoutResponse> GetPayoutAsync(
        Guid payoutId,
        CancellationToken cancellationToken = default);

    Task<StoreCapabilitiesResponse> GetStoreCapabilitiesAsync(CancellationToken cancellationToken = default);
}

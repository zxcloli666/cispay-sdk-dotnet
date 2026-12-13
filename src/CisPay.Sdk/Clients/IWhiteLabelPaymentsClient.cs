using CisPay.Sdk.Models.WhiteLabel;

namespace CisPay.Sdk.Clients;

public interface IWhiteLabelPaymentsClient
{
    Task<DirectSbpPaymentResponse> CreateDirectSbpPaymentAsync(
        DirectSbpPaymentCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<CardDirectBundleResponse> GetCardDirectBundleAsync(CancellationToken cancellationToken = default);

    Task<BundleVersionResponse> GetCardDirectBundleVersionAsync(CancellationToken cancellationToken = default);

    Task<CardDirectPaymentResponse> CreateCardDirectPaymentAsync(
        CardDirectPaymentRequest request,
        CancellationToken cancellationToken = default);

    Task<PaymentPayResponse> CompleteCardDirect3DsAsync(
        Guid transactionId,
        Complete3DsRequest request,
        CancellationToken cancellationToken = default);
}

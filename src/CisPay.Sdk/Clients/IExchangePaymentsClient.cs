using CisPay.Sdk.Models.Exchange;
using CisPay.Sdk.Models.Payments;

namespace CisPay.Sdk.Clients;

public interface IExchangePaymentsClient
{
    Task<PaymentResponse> CreateExchangePaymentAsync(
        ExchangePaymentCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<ExchangeDirectPaymentResponse> CreateExchangeDirectPaymentAsync(
        ExchangePaymentCreateRequest request,
        CancellationToken cancellationToken = default);
}

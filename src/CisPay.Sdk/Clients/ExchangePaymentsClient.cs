using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Models.Exchange;
using CisPay.Sdk.Models.Payments;
using CisPay.Sdk.Transport;

namespace CisPay.Sdk.Clients;

public sealed class ExchangePaymentsClient : IExchangePaymentsClient
{
    private readonly ICisPayTransport _transport;

    public ExchangePaymentsClient(ICisPayTransport transport)
    {
        Guard.NotNull(transport);
        _transport = transport;
    }

    public Task<PaymentResponse> CreateExchangePaymentAsync(
        ExchangePaymentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<ExchangePaymentCreateRequest, PaymentResponse>(
            "exchange/payments",
            request,
            cancellationToken);
    }

    public Task<ExchangeDirectPaymentResponse> CreateExchangeDirectPaymentAsync(
        ExchangePaymentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<ExchangePaymentCreateRequest, ExchangeDirectPaymentResponse>(
            "exchange/payments/direct",
            request,
            cancellationToken);
    }
}

using System.Net.Http;
using CisPay.Sdk.Clients;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.Transport;
using CisPay.Sdk.Webhooks;

namespace CisPay.Sdk;

public sealed class CisPayClient : ICisPayClient, IDisposable
{
    private readonly HttpClient? _ownedHttpClient;
    private bool _disposed;

    public CisPayClient(
        IPaymentsClient payments,
        IWhiteLabelPaymentsClient whiteLabel,
        IExchangePaymentsClient exchange,
        ISubscriptionsClient subscriptions,
        IWebhookHandler webhooks)
    {
        Guard.NotNull(payments);
        Guard.NotNull(whiteLabel);
        Guard.NotNull(exchange);
        Guard.NotNull(subscriptions);
        Guard.NotNull(webhooks);

        Payments = payments;
        WhiteLabel = whiteLabel;
        Exchange = exchange;
        Subscriptions = subscriptions;
        Webhooks = webhooks;
    }

    public CisPayClient(CisPayOptions options)
        : this(CreateOwnedHttpClient(options), options, ownsHttpClient: true)
    {
    }

    public CisPayClient(HttpClient httpClient, CisPayOptions options)
        : this(httpClient, options, ownsHttpClient: false)
    {
    }

    private CisPayClient(HttpClient httpClient, CisPayOptions options, bool ownsHttpClient)
    {
        try
        {
            Guard.NotNull(httpClient);
            CisPayOptionsValidator.ValidateOrThrow(options);

            var transport = new HttpCisPayTransport(httpClient, options);

            Payments = new PaymentsClient(transport);
            WhiteLabel = new WhiteLabelPaymentsClient(transport);
            Exchange = new ExchangePaymentsClient(transport);
            Subscriptions = new SubscriptionsClient(transport);
            Webhooks = new WebhookHandler(
                new WebhookSignatureVerifier(options.ApiKey),
                new WebhookPayloadParser());

            _ownedHttpClient = ownsHttpClient ? httpClient : null;
        }
        catch
        {
            if (ownsHttpClient)
            {
                httpClient.Dispose();
            }

            throw;
        }
    }

    public IPaymentsClient Payments { get; }

    public IWhiteLabelPaymentsClient WhiteLabel { get; }

    public IExchangePaymentsClient Exchange { get; }

    public ISubscriptionsClient Subscriptions { get; }

    public IWebhookHandler Webhooks { get; }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _ownedHttpClient?.Dispose();
    }

    private static HttpClient CreateOwnedHttpClient(CisPayOptions options)
    {
        CisPayOptionsValidator.ValidateOrThrow(options);
        return new HttpClient
        {
            Timeout = Timeout.InfiniteTimeSpan
        };
    }
}

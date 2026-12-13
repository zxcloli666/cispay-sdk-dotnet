using CisPay.Sdk.Clients;
using CisPay.Sdk.Webhooks;

namespace CisPay.Sdk;

public interface ICisPayClient
{
    IPaymentsClient Payments { get; }

    IWhiteLabelPaymentsClient WhiteLabel { get; }

    IExchangePaymentsClient Exchange { get; }

    ISubscriptionsClient Subscriptions { get; }

    IWebhookHandler Webhooks { get; }
}

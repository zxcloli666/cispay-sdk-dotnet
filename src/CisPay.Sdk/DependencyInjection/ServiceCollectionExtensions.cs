using CisPay.Sdk.Clients;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.Transport;
using CisPay.Sdk.Webhooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace CisPay.Sdk.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCisPayClient(
        this IServiceCollection services,
        Action<CisPayOptions> configure)
    {
        Guard.NotNull(services);
        Guard.NotNull(configure);

        services.AddOptions<CisPayOptions>()
            .Configure(configure)
            .ValidateOnStart();

        return AddCisPayCore(services);
    }

    public static IServiceCollection AddCisPayClient(
        this IServiceCollection services,
        IConfigurationSection configurationSection)
    {
        Guard.NotNull(services);
        Guard.NotNull(configurationSection);

        services.AddOptions<CisPayOptions>()
            .Bind(configurationSection)
            .ValidateOnStart();

        return AddCisPayCore(services);
    }

    private static IServiceCollection AddCisPayCore(IServiceCollection services)
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<CisPayOptions>, CisPayOptionsValidator>());

        services.TryAddTransient<CisPayAuthenticationHandler>();

        services.AddHttpClient(nameof(HttpCisPayTransport), client =>
            {
                client.Timeout = Timeout.InfiniteTimeSpan;
            })
            .AddHttpMessageHandler<CisPayAuthenticationHandler>()
            .AddTypedClient<ICisPayTransport>((httpClient, serviceProvider) =>
                new HttpCisPayTransport(
                    httpClient,
                    serviceProvider.GetRequiredService<IOptions<CisPayOptions>>()));

        services.TryAddTransient<IPaymentsClient, PaymentsClient>();
        services.TryAddTransient<IWhiteLabelPaymentsClient, WhiteLabelPaymentsClient>();
        services.TryAddTransient<IExchangePaymentsClient, ExchangePaymentsClient>();
        services.TryAddTransient<ISubscriptionsClient, SubscriptionsClient>();

        services.TryAddSingleton<IWebhookSignatureVerifier, WebhookSignatureVerifier>();
        services.TryAddSingleton<IWebhookParser, WebhookPayloadParser>();
        services.TryAddSingleton<IWebhookHandler, WebhookHandler>();

        services.TryAddTransient<ICisPayClient, CisPayClient>();

        return services;
    }
}

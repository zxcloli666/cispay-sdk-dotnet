using System.Net;
using System.Text.Json;
using CisPay.Sdk.Clients;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.DependencyInjection;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Serialization;
using CisPay.Sdk.Transport;
using CisPay.Sdk.Webhooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class DependencyInjectionAndDisposalTests
{
    [Fact]
    public void AddCisPayClient_WithAction_RegistersAllExpectedServices()
    {
        var services = new ServiceCollection();
        services.AddCisPayClient(opts =>
        {
            opts.ShopId = TestFactory.DefaultShopId;
            opts.ApiKey = TestFactory.DefaultApiKey;
            opts.Timeout = TimeSpan.FromSeconds(15);
        });

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICisPayClient>());
        Assert.NotNull(provider.GetRequiredService<IPaymentsClient>());
        Assert.NotNull(provider.GetRequiredService<IWhiteLabelPaymentsClient>());
        Assert.NotNull(provider.GetRequiredService<IExchangePaymentsClient>());
        Assert.NotNull(provider.GetRequiredService<ISubscriptionsClient>());
        Assert.NotNull(provider.GetRequiredService<IWebhookSignatureVerifier>());
        Assert.NotNull(provider.GetRequiredService<IWebhookParser>());
        Assert.NotNull(provider.GetRequiredService<IWebhookHandler>());
        Assert.NotNull(provider.GetRequiredService<ICisPayTransport>());
    }

    [Fact]
    public void AddCisPayClient_WithConfigurationSection_BindsAndValidatesOnStart()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["CisPay:BaseUrl"] = "https://sandbox.cispay.app/api",
                ["CisPay:ShopId"] = TestFactory.DefaultShopId.ToString("D"),
                ["CisPay:ApiKey"] = TestFactory.DefaultApiKey,
                ["CisPay:Timeout"] = "00:00:25"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddCisPayClient(config.GetSection(CisPayOptions.SectionName));

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<CisPayOptions>>().Value;

        Assert.Equal(new Uri("https://sandbox.cispay.app/api"), options.BaseUrl);
        Assert.Equal(TestFactory.DefaultShopId, options.ShopId);
        Assert.Equal(TestFactory.DefaultApiKey, options.ApiKey);
        Assert.Equal(TimeSpan.FromSeconds(25), options.Timeout);
        Assert.NotNull(provider.GetRequiredService<ICisPayClient>());
    }

    [Fact]
    public void AddCisPayClient_InvalidOptions_ThrowsOptionsValidationExceptionOnValidation()
    {
        var services = new ServiceCollection();
        services.AddCisPayClient(opts =>
        {
            opts.ShopId = Guid.Empty;
            opts.ApiKey = string.Empty;
            opts.Timeout = TimeSpan.Zero;
        });

        using var provider = services.BuildServiceProvider();

        var startupValidator = provider.GetService<IStartupValidator>();
        if (startupValidator is not null)
        {
            Assert.Throws<OptionsValidationException>(() => startupValidator.Validate());
        }

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<CisPayOptions>>().Value);
    }

    [Fact]
    public async Task CisPayClient_DisposalRules_RespectOwnership()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueJson(HttpStatusCode.OK, """{"pending_conversion_rub_kopecks":0,"available_usd_cents":0,"pending_payouts_usd_cents":0}""");

        using var callerHttpClient = new HttpClient(handler, disposeHandler: true);
        var borrowedClient = new CisPayClient(callerHttpClient, TestFactory.CreateOptions());
        borrowedClient.Dispose();
        borrowedClient.Dispose();

        Assert.False(handler.IsDisposed);
        var resp = await callerHttpClient.GetAsync("https://api.cispay.app/balance");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var ownedClient = new CisPayClient(TestFactory.CreateOptions());
        ownedClient.Dispose();
        ownedClient.Dispose();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => ownedClient.Payments.GetBalanceAsync());
    }

    [Fact]
    public void EnumConverter_RejectsUnknownValuesAndReadsCaseInsensitively()
    {
        var parsed = JsonSerializer.Deserialize<CardPayStepStatus>("\"3ds_v2_method\"", CisPayJsonOptions.Default);
        Assert.Equal(CardPayStepStatus.ThreeDsV2Method, parsed);

        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<CardPayStepStatus>("\"UNKNOWN_STEP\"", CisPayJsonOptions.Default));
    }
}

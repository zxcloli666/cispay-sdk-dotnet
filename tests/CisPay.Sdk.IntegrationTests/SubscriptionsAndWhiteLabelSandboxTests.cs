using System.Net;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Subscriptions;
using Xunit;

namespace CisPay.Sdk.IntegrationTests;

public sealed class SubscriptionsAndWhiteLabelSandboxTests : IClassFixture<SandboxFixture>
{
    private readonly SandboxFixture _fixture;

    public SubscriptionsAndWhiteLabelSandboxTests(SandboxFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ListSubscriptions_Succeeds()
    {
        using var client = _fixture.CreateClient();
        var list = await client.Subscriptions.ListSubscriptionsAsync(new SubscriptionListQuery
        {
            Limit = 5,
            Offset = 0
        });

        Assert.NotNull(list);
        Assert.NotNull(list.Items);
    }

    [Fact]
    public async Task SubscriptionLifecycle_RunsFullFlowOrHandlesForbiddenCleanly()
    {
        using var client = _fixture.CreateClient();

        SubscriptionResponse created;
        try
        {
            created = await client.Subscriptions.CreateSubscriptionAsync(new SubscriptionCreateRequest
            {
                Amount = 10000,
                Currency = "RUB",
                IntervalDays = 30,
                PaymentMethod = PaymentMethod.Sbp,
                CustomerId = $"cust-it-{Guid.NewGuid():N}",
                SubscriptionPurpose = "SDK integration test subscription"
            });
        }
        catch (CisPayApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            Assert.False(string.IsNullOrWhiteSpace(ex.Message));
            return;
        }

        Assert.NotEqual(Guid.Empty, created.Id);

        var detail = await client.Subscriptions.GetSubscriptionAsync(created.Id);
        Assert.Equal(created.Id, detail.Id);

        try
        {
            var updated = await client.Subscriptions.UpdateSubscriptionAsync(created.Id, new SubscriptionUpdateRequest
            {
                Amount = 15000,
                SubscriptionPurpose = "SDK integration test updated"
            });
            Assert.Equal(15000, updated.Amount);
        }
        catch (CisPayApiException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
        {
            Assert.False(string.IsNullOrWhiteSpace(ex.Message));
        }

        var cancelled = await client.Subscriptions.CancelSubscriptionAsync(created.Id);
        Assert.Equal(SubscriptionStatus.Cancelled, cancelled.Status);
    }

    [Fact]
    public async Task WhiteLabelBundleVersion_HandlesForbiddenOrReturnsVersion()
    {
        using var client = _fixture.CreateClient();

        try
        {
            var version = await client.WhiteLabel.GetCardDirectBundleVersionAsync();
            Assert.False(string.IsNullOrWhiteSpace(version.Version));
        }
        catch (CisPayApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            Assert.False(string.IsNullOrWhiteSpace(ex.Message));
        }
    }
}

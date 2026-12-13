using System.Text;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Webhooks;
using Xunit;

namespace CisPay.Sdk.IntegrationTests;

public sealed class WebhookSandboxContractTests : IClassFixture<SandboxFixture>
{
    private readonly SandboxFixture _fixture;

    public WebhookSandboxContractTests(SandboxFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void VerifyAndParse_PaymentWebhookFixture_SucceedsAndRejectsTampering()
    {
        using var client = _fixture.CreateClient();
        var txId = Guid.NewGuid();
        var subId = Guid.NewGuid();
        var body = $$"""
            {
              "id": "{{txId}}",
              "store_id": "{{_fixture.ShopId}}",
              "order_id": "{{SandboxFixture.UniqueOrderId()}}",
              "payment_method": "SBP",
              "status": "PAID",
              "amount": 10000,
              "currency": "RUB",
              "charged_amount": 10000,
              "merchant_revenue": 9700,
              "is_sandbox": true,
              "description": "Sandbox webhook fixture",
              "payload": "meta-1",
              "subscription_id": "{{subId}}",
              "paid_at": "2026-01-15T10:05:00+00:00",
              "timestamp": "2026-01-15T10:05:01+00:00"
            }
            """;

        var signature = _fixture.SignBody(body);
        var parsed = client.Webhooks.VerifyAndParse(Encoding.UTF8.GetBytes(body), signature);

        Assert.Equal(WebhookEventKind.Payment, parsed.Kind);
        Assert.NotNull(parsed.Payment);
        Assert.Equal(txId, parsed.Payment!.Id);
        Assert.Equal(_fixture.ShopId, parsed.Payment.StoreId);
        Assert.Equal(PublicTransactionStatus.Paid, parsed.Payment.Status);
        Assert.Equal(subId, parsed.Payment.SubscriptionId);

        Assert.Throws<CisPayWebhookException>(() =>
            client.Webhooks.VerifyAndParse(body + " ", signature));
    }

    [Theory]
    [InlineData(SubscriptionWebhookEvents.Activated, "ACTIVE", null, null)]
    [InlineData(SubscriptionWebhookEvents.Cancelled, "CANCELLED", SubscriptionEndReasons.CancelledByMerchant, WebhookInitiators.Merchant)]
    [InlineData(SubscriptionWebhookEvents.Failed, "FAILED", SubscriptionEndReasons.ChargesDeclined, WebhookInitiators.System)]
    public void VerifyAndParse_SubscriptionWebhookFixtures_Succeed(
        string eventName,
        string wireStatus,
        string? reason,
        string? initiatedBy)
    {
        using var client = _fixture.CreateClient();
        var subId = Guid.NewGuid();
        var reasonJson = reason is null ? "null" : $"\"{reason}\"";
        var initJson = initiatedBy is null ? "null" : $"\"{initiatedBy}\"";
        var endedJson = reason is null ? "null" : "\"2026-01-15T10:10:00+00:00\"";

        var body = $$"""
            {
              "event": "{{eventName}}",
              "object": "subscription",
              "id": "{{subId}}",
              "store_id": "{{_fixture.ShopId}}",
              "customer_id": "cust-fixture-1",
              "payment_method": "SBP",
              "status": "{{wireStatus}}",
              "amount": 10000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Sandbox subscription fixture",
              "reason": {{reasonJson}},
              "initiated_by": {{initJson}},
              "ended_at": {{endedJson}},
              "next_charge_at": "2026-02-14T10:00:00+00:00",
              "last_charge_at": null,
              "occurred_at": "2026-01-15T10:00:00+00:00",
              "timestamp": "2026-01-15T10:00:01+00:00"
            }
            """;

        var signature = _fixture.SignBody(body);
        var parsed = client.Webhooks.VerifyAndParse(body, signature, eventName);

        Assert.Equal(WebhookEventKind.Subscription, parsed.Kind);
        Assert.NotNull(parsed.Subscription);
        Assert.Equal(eventName, parsed.Subscription!.Event);
        Assert.Equal(subId, parsed.Subscription.Id);
        Assert.Equal(reason, parsed.Subscription.Reason);
        Assert.Equal(initiatedBy, parsed.Subscription.InitiatedBy);

        Assert.Throws<CisPayWebhookException>(() =>
            client.Webhooks.VerifyAndParse(body, signature, "subscription.mismatch"));
    }
}

using System.Text;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Webhooks;
using CisPay.Sdk.Webhooks;
using Microsoft.Extensions.Options;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class WebhookTests
{
    private static readonly Guid SampleTxId = Guid.Parse("01960000-0000-7000-8000-000000000401");
    private static readonly Guid SampleStoreId = Guid.Parse("01960000-0000-7000-8000-000000000402");
    private static readonly Guid SampleSubId = Guid.Parse("01960000-0000-7000-8000-000000000403");

    private static string PaymentJson(bool withOptionals) => withOptionals
        ? $$"""
          {
            "id": "{{SampleTxId}}",
            "store_id": "{{SampleStoreId}}",
            "order_id": "ord-wh-1",
            "payment_method": "SBP",
            "status": "PAID",
            "amount": 4000000000,
            "currency": "RUB",
            "charged_amount": 4050000000,
            "merchant_revenue": 3900000000,
            "is_sandbox": true,
            "description": "Order 1",
            "payload": "custom-meta",
            "subscription_id": "{{SampleSubId}}",
            "paid_at": "2026-01-15T10:05:00+00:00",
            "timestamp": "2026-01-15T10:05:01+00:00"
          }
          """
        : $$"""
          {
            "id": "{{SampleTxId}}",
            "store_id": "{{SampleStoreId}}",
            "order_id": "ord-wh-2",
            "payment_method": "CARD",
            "status": "FAILED",
            "amount": 10000,
            "currency": "RUB",
            "charged_amount": 10000,
            "merchant_revenue": 0,
            "is_sandbox": false,
            "description": null,
            "payload": null,
            "subscription_id": null,
            "paid_at": null,
            "timestamp": "2026-01-15T10:05:01+00:00"
          }
          """;

    private static string SubscriptionJson(string eventName, string status, string? reason, string? initiatedBy, string? endedAt)
    {
        var reasonJson = reason is null ? "null" : $"\"{reason}\"";
        var initJson = initiatedBy is null ? "null" : $"\"{initiatedBy}\"";
        var endedJson = endedAt is null ? "null" : $"\"{endedAt}\"";
        return $$"""
            {
              "event": "{{eventName}}",
              "object": "subscription",
              "id": "{{SampleSubId}}",
              "store_id": "{{SampleStoreId}}",
              "customer_id": "cust-wh-1",
              "payment_method": "SBP",
              "status": "{{status}}",
              "amount": 3000000000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Pro Plan",
              "reason": {{reasonJson}},
              "initiated_by": {{initJson}},
              "ended_at": {{endedJson}},
              "next_charge_at": "2026-02-14T10:00:00+00:00",
              "last_charge_at": null,
              "occurred_at": "2026-01-15T10:00:00+00:00",
              "timestamp": "2026-01-15T10:00:01+00:00"
            }
            """;
    }

    [Fact]
    public void SignatureVerifier_AcceptsValidHexAndRejectsInvalidVariants()
    {
        var verifier = new WebhookSignatureVerifier(Options.Create(TestFactory.CreateOptions()));
        var body = """{"id":"1","status":"PAID"}""";
        var bodyBytes = Encoding.UTF8.GetBytes(body);
        var validSig = TestFactory.ComputeHmacHex(TestFactory.DefaultApiKey, body);

        Assert.True(verifier.VerifySignature(body, validSig));
        Assert.True(verifier.VerifySignature(bodyBytes.AsSpan(), validSig.ToUpperInvariant()));

        Assert.False(verifier.VerifySignature(body, null));
        Assert.False(verifier.VerifySignature(body, string.Empty));
        Assert.False(verifier.VerifySignature(body, validSig[..^1]));
        Assert.False(verifier.VerifySignature(body, validSig + "00"));
        Assert.False(verifier.VerifySignature(body, new string('z', 64)));
        Assert.False(verifier.VerifySignature(body + " ", validSig));
        Assert.False(verifier.VerifySignature(bodyBytes.AsSpan(), new string('0', 64)));
    }

    [Fact]
    public void Parser_ParsesPaymentPayloadsWithAndWithoutOptionalFields()
    {
        var parser = new WebhookPayloadParser();

        var full = parser.Parse(PaymentJson(withOptionals: true));
        Assert.Equal(WebhookEventKind.Payment, full.Kind);
        Assert.Null(full.Subscription);
        Assert.NotNull(full.Payment);
        Assert.Equal(SampleSubId, full.Payment!.SubscriptionId);
        Assert.NotNull(full.Payment.PaidAt);
        Assert.Equal("custom-meta", full.Payment.Payload);
        Assert.Equal(4_000_000_000L, full.Payment.Amount);

        var minimal = parser.Parse(PaymentJson(withOptionals: false));
        Assert.Equal(WebhookEventKind.Payment, minimal.Kind);
        Assert.Null(minimal.Payment!.SubscriptionId);
        Assert.Null(minimal.Payment.PaidAt);
        Assert.Null(minimal.Payment.Payload);
        Assert.Equal(PublicTransactionStatus.Failed, minimal.Payment.Status);
    }

    [Theory]
    [InlineData(SubscriptionWebhookEvents.Activated, "ACTIVE", null, null, null, SubscriptionStatus.Active)]
    [InlineData(SubscriptionWebhookEvents.Cancelled, "CANCELLED", SubscriptionEndReasons.CancelledByMerchant, WebhookInitiators.Merchant, "2026-01-20T10:00:00+00:00", SubscriptionStatus.Cancelled)]
    [InlineData(SubscriptionWebhookEvents.Failed, "FAILED", SubscriptionEndReasons.FirstPaymentFailed, WebhookInitiators.System, "2026-01-15T10:10:00+00:00", SubscriptionStatus.Failed)]
    public void Parser_ParsesSubscriptionEventsAndVerifiesHeaderMatch(
        string eventName,
        string wireStatus,
        string? reason,
        string? initiatedBy,
        string? endedAt,
        SubscriptionStatus expectedStatus)
    {
        var parser = new WebhookPayloadParser();
        var json = SubscriptionJson(eventName, wireStatus, reason, initiatedBy, endedAt);

        var parsed = parser.Parse(json, eventName);
        Assert.Equal(WebhookEventKind.Subscription, parsed.Kind);
        Assert.Null(parsed.Payment);
        Assert.NotNull(parsed.Subscription);
        Assert.Equal(eventName, parsed.HeaderEventName);
        Assert.Equal(expectedStatus, parsed.Subscription!.Status);
        Assert.Equal(reason, parsed.Subscription.Reason);
        Assert.Equal(initiatedBy, parsed.Subscription.InitiatedBy);
        Assert.Equal(endedAt is not null, parsed.Subscription.EndedAt.HasValue);

        Assert.Throws<CisPayWebhookException>(() => parser.Parse(json, "subscription.other"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("{invalid")]
    [InlineData("null")]
    [InlineData("[1,2,3]")]
    [InlineData("\"hello\"")]
    [InlineData("""{"object":"subscription"}""")]
    [InlineData("""{"event":"","object":"subscription"}""")]
    [InlineData("""{"id":"01960000-0000-7000-8000-000000000401"}""")]
    [InlineData("""{"event":"subscription.activated","object":"subscription","id":"01960000-0000-7000-8000-000000000403"}""")]
    public void Parser_ThrowsCisPayWebhookExceptionOnMalformedOrIncompletePayloads(string badPayload)
    {
        var parser = new WebhookPayloadParser();
        Assert.Throws<CisPayWebhookException>(() => parser.Parse(badPayload));
    }

    [Fact]
    public void WebhookHandler_VerifyAndParse_EnforcesSignatureOnStringAndSpan()
    {
        var handler = new WebhookHandler(
            new WebhookSignatureVerifier(TestFactory.DefaultApiKey),
            new WebhookPayloadParser());

        var json = SubscriptionJson(
            SubscriptionWebhookEvents.Activated,
            "ACTIVE",
            null,
            null,
            null);
        var bytes = Encoding.UTF8.GetBytes(json);
        var sig = TestFactory.ComputeHmacHex(TestFactory.DefaultApiKey, json);

        var evFromString = handler.VerifyAndParse(json, sig, SubscriptionWebhookEvents.Activated);
        var evFromSpan = handler.VerifyAndParse(bytes.AsSpan(), sig, SubscriptionWebhookEvents.Activated);

        Assert.Equal(WebhookEventKind.Subscription, evFromString.Kind);
        Assert.Equal(WebhookEventKind.Subscription, evFromSpan.Kind);

        Assert.Throws<CisPayWebhookException>(() =>
            handler.VerifyAndParse(json, new string('a', 64), SubscriptionWebhookEvents.Activated));
        Assert.Throws<CisPayWebhookException>(() =>
            handler.VerifyAndParse(bytes.AsSpan(), "bad-sig", SubscriptionWebhookEvents.Activated));
    }
}

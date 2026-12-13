using System.Net;
using System.Text.Json;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Subscriptions;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class SubscriptionsClientTests
{
    [Fact]
    public async Task CreateAndListAndGetSubscription_VerifyUrlsQueriesAndDeserialization()
    {
        var handler = new StubHttpMessageHandler();
        var subId = Guid.Parse("01960000-0000-7000-8000-000000000301");
        var chargeId = Guid.Parse("01960000-0000-7000-8000-000000000302");
        var subJson = $$"""
            {
              "id": "{{subId}}",
              "status": "PENDING",
              "payment_method": "SBP",
              "amount": 3000000000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Pro Plan",
              "customer_id": "cust-sub-1",
              "retry_count": 0,
              "created_at": "2026-01-15T10:00:00+00:00",
              "payment_url": "https://pay.cispay.app/sub/1"
            }
            """;
        handler.EnqueueJson(HttpStatusCode.OK, subJson);
        handler.EnqueueJson(HttpStatusCode.OK, $$"""{"items":[{{subJson}}],"limit":25,"offset":10,"has_more":false}""");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{subId}}",
              "status": "ACTIVE",
              "payment_method": "SBP",
              "amount": 3000000000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Pro Plan",
              "customer_id": "cust-sub-1",
              "retry_count": 1,
              "next_charge_at": "2026-02-14T10:00:00+00:00",
              "last_charge_at": "2026-01-15T10:05:00+00:00",
              "created_at": "2026-01-15T10:00:00+00:00",
              "charges": [{
                "id": "{{chargeId}}",
                "status": "PAID",
                "amount": 3000000000,
                "charged_amount": 3000000000,
                "description": "Cycle 1",
                "paid_at": "2026-01-15T10:05:00+00:00",
                "created_at": "2026-01-15T10:00:00+00:00"
              }]
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var created = await client.Subscriptions.CreateSubscriptionAsync(new SubscriptionCreateRequest
        {
            Amount = 3_000_000_000L,
            IntervalDays = 30,
            PaymentMethod = PaymentMethod.Sbp,
            CustomerId = "cust-sub-1",
            SubscriptionPurpose = "Pro Plan"
        });
        var listed = await client.Subscriptions.ListSubscriptionsAsync(new SubscriptionListQuery
        {
            Limit = 25,
            Offset = 10,
            Status = SubscriptionStatus.Active
        });
        var detail = await client.Subscriptions.GetSubscriptionAsync(subId);

        Assert.Equal("https://api.cispay.app/subscriptions", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal("https://api.cispay.app/subscriptions?limit=25&offset=10&status=ACTIVE", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal($"https://api.cispay.app/subscriptions/{subId:D}", handler.Requests[2].RequestUri?.AbsoluteUri);

        Assert.Equal(3_000_000_000L, created.Amount);
        Assert.Single(listed.Items);
        Assert.Equal(SubscriptionStatus.Active, detail.Status);
        var charge = Assert.Single(detail.Charges);
        Assert.Equal(chargeId, charge.Id);
        Assert.Equal(PublicTransactionStatus.Paid, charge.Status);
    }

    [Fact]
    public async Task UpdateSubscriptionAsync_OmitsNullFieldsAndUsesPatch()
    {
        var handler = new StubHttpMessageHandler();
        var subId = Guid.Parse("01960000-0000-7000-8000-000000000303");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{subId}}",
              "status": "ACTIVE",
              "payment_method": "CARD",
              "amount": 199000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Updated Plan",
              "customer_id": "cust-1",
              "retry_count": 0,
              "created_at": "2026-01-15T10:00:00+00:00"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var updated = await client.Subscriptions.UpdateSubscriptionAsync(subId, new SubscriptionUpdateRequest
        {
            Amount = 199000,
            IntervalDays = null,
            SubscriptionPurpose = null
        });

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Patch, req.Method);
        Assert.Equal($"https://api.cispay.app/subscriptions/{subId:D}", req.RequestUri?.AbsoluteUri);
        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal(199000L, doc.RootElement.GetProperty("amount").GetInt64());
        Assert.False(doc.RootElement.TryGetProperty("interval_days", out _));
        Assert.False(doc.RootElement.TryGetProperty("subscription_purpose", out _));
        Assert.Equal(199000L, updated.Amount);
    }

    [Fact]
    public async Task CancelSubscriptionAsync_SendsEmptyPostBodyAndValidatesIds()
    {
        var handler = new StubHttpMessageHandler();
        var subId = Guid.Parse("01960000-0000-7000-8000-000000000304");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{subId}}",
              "status": "CANCELLED",
              "ended_reason": "cancelled_by_merchant",
              "ended_at": "2026-01-16T10:00:00+00:00",
              "payment_method": "SBP",
              "amount": 100000,
              "currency": "RUB",
              "interval_days": 30,
              "subscription_purpose": "Plan",
              "customer_id": "cust-1",
              "retry_count": 0,
              "created_at": "2026-01-15T10:00:00+00:00"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var cancelled = await client.Subscriptions.CancelSubscriptionAsync(subId);

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal($"https://api.cispay.app/subscriptions/{subId:D}/cancel", req.RequestUri?.AbsoluteUri);
        Assert.False(req.HasContent);
        Assert.Null(req.Body);
        Assert.Equal(SubscriptionStatus.Cancelled, cancelled.Status);
        Assert.Equal("cancelled_by_merchant", cancelled.EndedReason);

        await Assert.ThrowsAsync<ArgumentException>(() => client.Subscriptions.GetSubscriptionAsync(Guid.Empty));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Subscriptions.UpdateSubscriptionAsync(Guid.Empty, new SubscriptionUpdateRequest()));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Subscriptions.CancelSubscriptionAsync(Guid.Empty));
    }
}

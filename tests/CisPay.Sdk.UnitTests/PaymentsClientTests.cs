using System.Net;
using System.Text.Json;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Payments;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class PaymentsClientTests
{
    [Fact]
    public async Task CreatePaymentAsync_SerializesSnakeCaseOmitsNullsAndDeserializesLargeAmounts()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000101");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{txId}}",
              "order_id": "ord-large-1",
              "status": "PENDING",
              "amount": 5000000000,
              "charged_amount": 5150000000,
              "payment_url": "https://pay.cispay.app/t/1",
              "payload": null,
              "source_currency": "USD",
              "source_amount": 3000000000,
              "fx_rate": 92.4567,
              "created_at": "2026-01-15T10:20:30+00:00"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var response = await client.Payments.CreatePaymentAsync(new PaymentCreateRequest
        {
            Amount = 5_000_000_000L,
            OrderId = "ord-large-1",
            PaymentMethod = PaymentMethod.Sbp,
            Description = "Large order",
            Payload = null
        });

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("https://api.cispay.app/payments", req.RequestUri?.AbsoluteUri);

        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal(5_000_000_000L, doc.RootElement.GetProperty("amount").GetInt64());
        Assert.Equal("ord-large-1", doc.RootElement.GetProperty("order_id").GetString());
        Assert.Equal("RUB", doc.RootElement.GetProperty("currency").GetString());
        Assert.Equal("SBP", doc.RootElement.GetProperty("payment_method").GetString());
        Assert.False(doc.RootElement.TryGetProperty("payload", out _));
        Assert.False(doc.RootElement.TryGetProperty("customer_id", out _));

        Assert.Equal(txId, response.Id);
        Assert.Equal(PublicTransactionStatus.Pending, response.Status);
        Assert.Equal(5_000_000_000L, response.Amount);
        Assert.Equal(5_150_000_000L, response.ChargedAmount);
        Assert.Equal(3_000_000_000L, response.SourceAmount);
        Assert.Equal(92.4567m, response.FxRate);
    }

    [Fact]
    public async Task GetPaymentStatusAsync_EscapesQueryParamsAndDeserializesFullStatus()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000102");
        var statusJson = $$"""
            {
              "id": "{{txId}}",
              "order_id": "ord/a&b=1",
              "status": "PAID",
              "amount": 2500000000,
              "charged_amount": 2550000000,
              "payment_method": "CRYPTO",
              "method_selection_required": false,
              "selectable_methods": [{"method": "CRYPTO", "available": true, "reason": null}],
              "currency": "RUB",
              "store_name": "Demo Store",
              "available_methods": ["CARD", "SBP", "CRYPTO"],
              "is_sandbox": true,
              "is_subscription": true,
              "subscription_interval_days": 30,
              "checkout_template": "simple",
              "checkout_theme": "dark",
              "sbp_retry_available": false,
              "crypto_networks": [{"chain": "TRC20", "title": "TRON", "assets": ["USDT"]}],
              "crypto": {
                "chain": "TRC20",
                "title": "TRON",
                "address": "T123",
                "asset": "USDT",
                "amount": "25.123456",
                "usd_amount": "25.12",
                "rate_usd": "1.0001",
                "expires_at": "2026-01-15T11:00:00+00:00"
              },
              "payment_in_progress": false,
              "paid_at": "2026-01-15T10:25:00+00:00",
              "created_at": "2026-01-15T10:20:00+00:00",
              "link_pre_visit_expiry_minutes": 30,
              "link_post_visit_expiry_minutes": 15,
              "expires_in_seconds": 900
            }
            """;
        handler.EnqueueJson(HttpStatusCode.OK, statusJson);
        handler.EnqueueJson(HttpStatusCode.OK, statusJson);

        using var client = TestFactory.CreateClient(handler);
        var byOrder = await client.Payments.GetPaymentStatusByOrderIdAsync("ord/a&b=1");
        var byId = await client.Payments.GetPaymentStatusByIdAsync(txId);

        Assert.Equal("https://api.cispay.app/payments/status?order_id=ord%2Fa%26b%3D1", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal($"https://api.cispay.app/payments/status?id={txId:D}", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal(PublicTransactionStatus.Paid, byOrder.Status);
        Assert.Equal(PaymentMethod.Crypto, byOrder.PaymentMethod);
        Assert.Equal("25.123456", byOrder.Crypto?.Amount);
        Assert.True(byOrder.IsSubscription);
        Assert.Equal(30, byOrder.SubscriptionIntervalDays);
        Assert.Equal(txId, byId.Id);
    }

    [Fact]
    public async Task RefundPaymentAsync_OmitsAmountOnFullRefundAndIncludesOnPartialRefund()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000103");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""{"transaction_id":"{{txId}}","status":"REFUNDED","refund_status":"DONE"}""");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""{"transaction_id":"{{txId}}","status":"PAID","refund_status":"PARTIAL"}""");

        using var client = TestFactory.CreateClient(handler);
        var full = await client.Payments.RefundPaymentAsync(txId, new TransactionRefundRequest
        {
            ConfirmAmount = 3_000_000_000L
        });
        var partial = await client.Payments.RefundPaymentAsync(txId, new TransactionRefundRequest
        {
            ConfirmAmount = 3_000_000_000L,
            Amount = 500_000L
        });

        Assert.Equal($"https://api.cispay.app/payments/refund?id={txId:D}", handler.Requests[0].RequestUri?.AbsoluteUri);
        using var fullDoc = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal(3_000_000_000L, fullDoc.RootElement.GetProperty("confirm_amount").GetInt64());
        Assert.False(fullDoc.RootElement.TryGetProperty("amount", out _));

        using var partialDoc = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal(500_000L, partialDoc.RootElement.GetProperty("amount").GetInt64());
        Assert.Equal(PublicTransactionStatus.Refunded, full.Status);
        Assert.Equal("PARTIAL", partial.RefundStatus);
    }

    [Fact]
    public async Task ListTransactionsAndBalanceAndConversions_VerifyQueryAndResponseTypes()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000104");
        var convId = Guid.Parse("01960000-0000-7000-8000-000000000105");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "items": [{
                "id": "{{txId}}",
                "order_id": "o-1",
                "payment_method": "CARD",
                "status": "PAID",
                "amount": 3000000000,
                "charged_amount": 3050000000,
                "merchant_revenue": -150000,
                "partial_refund_amount": 500000,
                "is_sandbox": true,
                "created_at": "2026-01-15T10:00:00+00:00"
              }],
              "limit": 20,
              "offset": 5,
              "has_more": true
            }
            """);
        handler.EnqueueJson(HttpStatusCode.OK, """
            {
              "pending_conversion_rub_kopecks": 4000000000,
              "available_usd_cents": 3500000000,
              "pending_payouts_usd_cents": 120000
            }
            """);
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "items": [{
                "id": "{{convId}}",
                "converted_at": "2026-01-15T12:00:00+00:00",
                "period_end": "2026-01-15T12:00:00+00:00",
                "payment_method": "SBP",
                "amount_rub_kopecks": -500000,
                "amount_usd_cents": -550,
                "rub_per_usd": "90.9091",
                "related_transaction_id": "{{txId}}"
              }],
              "limit": 10,
              "offset": 0,
              "has_more": false
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var from = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var to = new DateTimeOffset(2026, 1, 31, 23, 59, 59, TimeSpan.FromHours(3));

        var txList = await client.Payments.ListTransactionsAsync(new TransactionListQuery
        {
            Limit = 20,
            Offset = 5,
            Status = PublicTransactionStatus.Paid
        });
        var balance = await client.Payments.GetBalanceAsync();
        var conversions = await client.Payments.ListConversionsAsync(new ConversionListQuery
        {
            Limit = 10,
            Offset = 0,
            DateFrom = from,
            DateTo = to
        });

        Assert.Equal("https://api.cispay.app/transactions?limit=20&offset=5&status=PAID", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal("https://api.cispay.app/balance", handler.Requests[1].RequestUri?.AbsoluteUri);
        var convUrl = handler.Requests[2].RequestUri?.AbsoluteUri;
        Assert.StartsWith("https://api.cispay.app/conversions?limit=10&offset=0&date_from=", convUrl);
        Assert.Contains("%2B00%3A00", convUrl);
        Assert.Contains("%2B03%3A00", convUrl);

        Assert.Equal(-150000L, txList.Items[0].MerchantRevenue);
        Assert.Equal(4_000_000_000L, balance.PendingConversionRubKopecks);
        Assert.Equal(-500000L, conversions.Items[0].AmountRubKopecks);
        Assert.Equal("90.9091", conversions.Items[0].RubPerUsd);
    }

    [Fact]
    public async Task PayoutsAndStoreCapabilities_VerifyRequestsAndValidationGuards()
    {
        var handler = new StubHttpMessageHandler();
        var payoutId = Guid.Parse("01960000-0000-7000-8000-000000000106");
        var storeId = Guid.Parse("01960000-0000-7000-8000-000000000107");
        var payoutJson = $$"""
            {
              "id": "{{payoutId}}",
              "method": "CRYPTO",
              "amount_usd_cents": 3000000000,
              "wallet_address": "TAddr",
              "network": "TRC20",
              "status": "AWAITING_CONFIRM",
              "remaining_balance_usd_cents": 500000,
              "created_at": "2026-01-15T12:00:00+00:00"
            }
            """;
        handler.EnqueueJson(HttpStatusCode.OK, payoutJson);
        handler.EnqueueJson(HttpStatusCode.OK, payoutJson);
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "store_id": "{{storeId}}",
              "store_name": "Sandbox Store",
              "is_active": true,
              "direct_sbp_enabled": false,
              "payment_methods": [
                {"payment_method": "SBP", "is_active": true, "system_fee_percent": 3, "customer_fee_share_percent": 0}
              ]
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var created = await client.Payments.CreatePayoutAsync(new MerchantPayoutCreateRequest
        {
            Method = PayoutMethod.Crypto,
            AmountUsdCents = 3_000_000_000L,
            WalletAddress = "TAddr",
            Network = PayoutNetwork.Trc20
        });
        var fetched = await client.Payments.GetPayoutAsync(payoutId);
        var caps = await client.Payments.GetStoreCapabilitiesAsync();

        Assert.Equal("https://api.cispay.app/payouts", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal($"https://api.cispay.app/payouts/{payoutId:D}", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal("https://api.cispay.app/store/capabilities", handler.Requests[2].RequestUri?.AbsoluteUri);
        Assert.Equal(PayoutStatus.AwaitingConfirm, created.Status);
        Assert.Equal(payoutId, fetched.Id);
        Assert.Equal(storeId, caps.StoreId);
        Assert.Single(caps.PaymentMethods);

        await Assert.ThrowsAsync<ArgumentException>(() => client.Payments.GetPaymentStatusAsync(new PaymentStatusQuery()));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Payments.GetPaymentStatusByIdAsync(Guid.Empty));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Payments.GetPaymentStatusByOrderIdAsync(" "));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Payments.RefundPaymentAsync(Guid.Empty, new TransactionRefundRequest { ConfirmAmount = 100 }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Payments.GetPayoutAsync(Guid.Empty));
    }
}

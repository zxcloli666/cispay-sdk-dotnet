using System.Net;
using System.Text;
using System.Text.Json;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Exchange;
using CisPay.Sdk.Models.WhiteLabel;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class WhiteLabelAndExchangeClientTests
{
    [Fact]
    public async Task CreateDirectSbpPaymentAsync_PostsExpectedPayloadAndDeserializes()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000201");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{txId}}",
              "order_id": "sbp-1",
              "status": "PENDING",
              "amount": 150000,
              "charged_amount": 155000,
              "sbp_qr_payload": "https://qr.nspk.ru/abc",
              "expires_in_seconds": 900,
              "created_at": "2026-01-15T10:00:00+00:00",
              "payload": "meta"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var result = await client.WhiteLabel.CreateDirectSbpPaymentAsync(new DirectSbpPaymentCreateRequest
        {
            Amount = 150000,
            OrderId = "sbp-1",
            CustomerId = "cust-1",
            CustomerIp = "203.0.113.10",
            Payload = "meta"
        });

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("https://api.cispay.app/payments/sbp-direct", req.RequestUri?.AbsoluteUri);
        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal("203.0.113.10", doc.RootElement.GetProperty("customer_ip").GetString());
        Assert.False(doc.RootElement.TryGetProperty("merchant_url", out _));
        Assert.Equal("https://qr.nspk.ru/abc", result.SbpQrPayload);
    }

    [Fact]
    public async Task GetCardDirectBundleAndVersion_ParsesCaseInsensitiveHeadersAndJson()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueResponse((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("window.cispay=1;", Encoding.UTF8, "application/javascript")
            };
            response.Headers.TryAddWithoutValidation("x-bundle-version", "2.4.1");
            response.Headers.TryAddWithoutValidation("x-bundle-released-at", "1736935200");
            response.Headers.TryAddWithoutValidation("x-bundle-expires", "Wed, 15 Jan 2026 12:00:00 GMT");
            return Task.FromResult(response);
        });
        handler.EnqueueJson(HttpStatusCode.OK, """
            {
              "version": "2.4.1",
              "released_at": 1736935200,
              "previous_valid_until": 1736938800,
              "next_release_at": 1737021600
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var bundle = await client.WhiteLabel.GetCardDirectBundleAsync();
        var version = await client.WhiteLabel.GetCardDirectBundleVersionAsync();

        Assert.Equal("https://api.cispay.app/payments/card-direct/bundle", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal("https://api.cispay.app/payments/card-direct/bundle/version", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal("window.cispay=1;", bundle.ScriptContent);
        Assert.Equal("2.4.1", bundle.BundleVersion);
        Assert.Equal(1736935200L, bundle.ReleasedAt);
        Assert.Equal("Wed, 15 Jan 2026 12:00:00 GMT", bundle.Expires);
        Assert.Equal("2.4.1", version.Version);
        Assert.Equal(1736938800L, version.PreviousValidUntil);
    }

    [Theory]
    [InlineData("SUCCESS", CardPayStepStatus.Success)]
    [InlineData("3DS_V1", CardPayStepStatus.ThreeDsV1)]
    [InlineData("3DS_V2_METHOD", CardPayStepStatus.ThreeDsV2Method)]
    [InlineData("3DS_V2_CHALLENGE", CardPayStepStatus.ThreeDsV2Challenge)]
    [InlineData("PENDING", CardPayStepStatus.Pending)]
    [InlineData("ERROR", CardPayStepStatus.Error)]
    public async Task CreateCardDirectPaymentAsync_HandlesAllStepStatusesAndHiddenRequestUrls(
        string wireStatus,
        CardPayStepStatus expectedStatus)
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000202");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{txId}}",
              "order_id": "card-1",
              "status": "PENDING",
              "amount": 50000,
              "charged_amount": 51000,
              "expires_in_seconds": 600,
              "created_at": "2026-01-15T10:00:00+00:00",
              "step": {
                "status": "{{wireStatus}}",
                "action": "https://acs.example/3ds",
                "hidden_request_1_url": "https://acs.example/h1",
                "hidden_request_2_url": "https://acs.example/h2",
                "three_ds_method_data": "method-data",
                "gateway_session_id": "gw-1"
              }
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var result = await client.WhiteLabel.CreateCardDirectPaymentAsync(new CardDirectPaymentRequest
        {
            Amount = 50000,
            OrderId = "card-1",
            Card = "encrypted-card-blob",
            CustomerIp = "203.0.113.11"
        });

        Assert.Equal("https://api.cispay.app/payments/card-direct", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal(expectedStatus, result.Step.Status);
        Assert.Equal("https://acs.example/h1", result.Step.HiddenRequest1Url);
        Assert.Equal("https://acs.example/h2", result.Step.HiddenRequest2Url);
        Assert.Equal("gw-1", result.Step.GatewaySessionId);
    }

    [Fact]
    public async Task CompleteCardDirect3DsAsync_PostsToExpectedPathAndValidatesId()
    {
        var handler = new StubHttpMessageHandler();
        var txId = Guid.Parse("01960000-0000-7000-8000-000000000203");
        handler.EnqueueJson(HttpStatusCode.OK, """
            {
              "status": "3DS_V2_CHALLENGE",
              "action": "https://acs.example/challenge",
              "creq": "creq-token",
              "three_ds_session_data": "sess-data"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var step = await client.WhiteLabel.CompleteCardDirect3DsAsync(txId, new Complete3DsRequest
        {
            GatewaySessionId = "gw-1",
            ThreeDsMethodData = "method-data",
            BankOperationId = "bank-op-1"
        });

        Assert.Equal($"https://api.cispay.app/payments/card-direct/{txId:D}/complete-3ds", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal(CardPayStepStatus.ThreeDsV2Challenge, step.Status);
        Assert.Equal("creq-token", step.Creq);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.WhiteLabel.CompleteCardDirect3DsAsync(Guid.Empty, new Complete3DsRequest
            {
                GatewaySessionId = "gw-1",
                ThreeDsMethodData = "m"
            }));
    }

    [Fact]
    public async Task ExchangeEndpoints_PostExpectedPayloadsAndDeserializeBothVariants()
    {
        var handler = new StubHttpMessageHandler();
        var txId1 = Guid.Parse("01960000-0000-7000-8000-000000000204");
        var txId2 = Guid.Parse("01960000-0000-7000-8000-000000000205");
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{txId1}}",
              "order_id": "ex-1",
              "status": "PENDING",
              "amount": 200000,
              "charged_amount": 204000,
              "payment_url": "https://pay.cispay.app/ex/1",
              "created_at": "2026-01-15T10:00:00+00:00"
            }
            """);
        handler.EnqueueJson(HttpStatusCode.OK, $$"""
            {
              "id": "{{txId2}}",
              "order_id": "ex-2",
              "status": "PENDING",
              "amount": 200000,
              "charged_amount": 204000,
              "payment_link": "https://bank.example/pay/2",
              "expires_in_seconds": 600,
              "created_at": "2026-01-15T10:00:00+00:00"
            }
            """);

        using var client = TestFactory.CreateClient(handler);
        var reqBody = new ExchangePaymentCreateRequest
        {
            CustomerIp = "203.0.113.12",
            CustomerUserAgent = "TestAgent/1.0",
            CustomerPhoneOrCard = "+79001234567",
            CustomerBankCode = "100000000111",
            CustomerId = "cust-ex",
            CustomerEmail = "user@example.com",
            ReceiveAddress = "TReceiveAddr",
            ReceiveCurrency = "USDT_TRC20",
            Amount = 200000,
            OrderId = "ex-1"
        };

        var standard = await client.Exchange.CreateExchangePaymentAsync(reqBody);
        var direct = await client.Exchange.CreateExchangeDirectPaymentAsync(reqBody with { OrderId = "ex-2" });

        Assert.Equal("https://api.cispay.app/exchange/payments", handler.Requests[0].RequestUri?.AbsoluteUri);
        Assert.Equal("https://api.cispay.app/exchange/payments/direct", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal("https://pay.cispay.app/ex/1", standard.PaymentUrl);
        Assert.Equal("https://bank.example/pay/2", direct.PaymentLink);
    }
}

using System.Net;
using CisPay.Sdk.Configuration;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Payments;
using CisPay.Sdk.Transport;
using Microsoft.Extensions.Options;
using Xunit;

namespace CisPay.Sdk.UnitTests;

public sealed class TransportAndAuthTests
{
    [Fact]
    public async Task StandaloneClient_InjectsAuthHeadersPreservesPathPrefixAndDoesNotMutateUsedHttpClient()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueText(HttpStatusCode.OK, "warmup");
        handler.EnqueueJson(HttpStatusCode.OK, """{"pending_conversion_rub_kopecks":0,"available_usd_cents":0,"pending_payouts_usd_cents":0}""");
        handler.EnqueueJson(HttpStatusCode.OK, """{"pending_conversion_rub_kopecks":0,"available_usd_cents":0,"pending_payouts_usd_cents":0}""");

        var originalBaseAddress = new Uri("https://unrelated.example.com/prefix");
        var originalTimeout = TimeSpan.FromSeconds(42);
        using var callerHttpClient = new HttpClient(handler, disposeHandler: false)
        {
            BaseAddress = originalBaseAddress,
            Timeout = originalTimeout
        };

        await callerHttpClient.GetAsync("warmup");

        using var clientA = new CisPayClient(callerHttpClient, TestFactory.CreateOptions("https://sandbox.cispay.app/v1/api"));
        using var clientB = new CisPayClient(callerHttpClient, TestFactory.CreateOptions("https://sandbox.cispay.app/v1/api/"));

        await clientA.Payments.GetBalanceAsync();
        await clientB.Payments.GetBalanceAsync();

        Assert.Equal(originalBaseAddress, callerHttpClient.BaseAddress);
        Assert.Equal(originalTimeout, callerHttpClient.Timeout);
        Assert.Equal("https://sandbox.cispay.app/v1/api/balance", handler.Requests[1].RequestUri?.AbsoluteUri);
        Assert.Equal("https://sandbox.cispay.app/v1/api/balance", handler.Requests[2].RequestUri?.AbsoluteUri);

        Assert.Equal(TestFactory.DefaultShopId.ToString("D"), Assert.Single(handler.Requests[1].Headers["X-Shop-ID"]));
        Assert.Equal(TestFactory.DefaultApiKey, Assert.Single(handler.Requests[1].Headers["X-Api-Key"]));
    }

    [Fact]
    public async Task AuthenticationHandler_AddsHeadersWithoutDuplicatingExistingOnes()
    {
        var inner = new StubHttpMessageHandler();
        inner.EnqueueText(HttpStatusCode.OK, "ok");
        inner.EnqueueText(HttpStatusCode.OK, "ok");

        var authHandler = new CisPayAuthenticationHandler(Options.Create(TestFactory.CreateOptions()))
        {
            InnerHandler = inner
        };
        using var invoker = new HttpMessageInvoker(authHandler);

        using var req1 = new HttpRequestMessage(HttpMethod.Get, "https://api.cispay.app/balance");
        await invoker.SendAsync(req1, CancellationToken.None);

        using var req2 = new HttpRequestMessage(HttpMethod.Get, "https://api.cispay.app/balance");
        req2.Headers.TryAddWithoutValidation("X-Shop-ID", TestFactory.DefaultShopId.ToString("D"));
        req2.Headers.TryAddWithoutValidation("X-Api-Key", TestFactory.DefaultApiKey);
        await invoker.SendAsync(req2, CancellationToken.None);

        Assert.Single(inner.Requests[0].Headers["X-Shop-ID"]);
        Assert.Single(inner.Requests[0].Headers["X-Api-Key"]);
        Assert.Single(inner.Requests[1].Headers["X-Shop-ID"]);
        Assert.Single(inner.Requests[1].Headers["X-Api-Key"]);
    }

    [Fact]
    public async Task Transport_EnforcesPerRequestTimeoutAndPropagatesCallerCancellation()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueResponse(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        handler.EnqueueResponse(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var fastTimeoutClient = TestFactory.CreateClient(handler, timeout: TimeSpan.FromMilliseconds(40));
        var timeoutEx = await Assert.ThrowsAsync<CisPayException>(() => fastTimeoutClient.Payments.GetBalanceAsync());
        Assert.IsAssignableFrom<OperationCanceledException>(timeoutEx.InnerException);

        using var normalClient = TestFactory.CreateClient(handler, timeout: TimeSpan.FromSeconds(10));
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(40));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => normalClient.Payments.GetBalanceAsync(cts.Token));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, """{"detail":"Duplicate order_id"}""", "Duplicate order_id")]
    [InlineData(HttpStatusCode.Unauthorized, """{"detail":"Invalid credentials"}""", "Invalid credentials")]
    [InlineData(HttpStatusCode.Forbidden, """{"detail":"White label disabled"}""", "White label disabled")]
    [InlineData(HttpStatusCode.NotFound, """{"detail":"Payment not found"}""", "Payment not found")]
    public async Task Transport_ParsesDetailErrorResponsesIntoCisPayApiException(
        HttpStatusCode statusCode,
        string body,
        string expectedDetail)
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueJson(statusCode, body);

        using var client = TestFactory.CreateClient(handler);
        var ex = await Assert.ThrowsAsync<CisPayApiException>(() => client.Payments.GetBalanceAsync());

        Assert.Equal(statusCode, ex.StatusCode);
        Assert.Equal(expectedDetail, ex.Detail);
        Assert.Equal(body, ex.ResponseBody);
        Assert.DoesNotContain("CisPayValidationException", ex.GetType().Name);
    }

    [Fact]
    public async Task Transport_Parses422ValidationErrorsNonJsonErrorsEmpty2xxAndRawErrors()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueJson(HttpStatusCode.UnprocessableEntity, """
            {
              "detail": [
                {"loc": ["body", "amount"], "msg": "Input should be greater than 0", "type": "greater_than"},
                {"loc": ["body", 0, "order_id"], "msg": "Field required", "type": "missing"}
              ]
            }
            """);
        handler.EnqueueText(HttpStatusCode.BadGateway, "<html>502 Bad Gateway</html>", "text/html");
        handler.EnqueueText(HttpStatusCode.OK, "   ", "application/json");
        handler.EnqueueText(HttpStatusCode.OK, "{not-json", "application/json");
        handler.EnqueueJson(HttpStatusCode.Forbidden, """{"detail":"Bundle disabled"}""");

        using var client = TestFactory.CreateClient(handler);

        var valEx = await Assert.ThrowsAsync<CisPayValidationException>(() => client.Payments.GetBalanceAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, valEx.StatusCode);
        Assert.Equal(2, valEx.Errors.Count);
        Assert.Equal(["body", "amount"], valEx.Errors[0].Location);
        Assert.Equal("greater_than", valEx.Errors[0].ErrorType);
        Assert.Equal(["body", "0", "order_id"], valEx.Errors[1].Location);

        var gatewayEx = await Assert.ThrowsAsync<CisPayApiException>(() => client.Payments.GetBalanceAsync());
        Assert.Equal(HttpStatusCode.BadGateway, gatewayEx.StatusCode);
        Assert.Null(gatewayEx.Detail);
        Assert.Contains("502", gatewayEx.ResponseBody);

        var empty2xxEx = await Assert.ThrowsAsync<CisPayApiException>(() => client.Payments.GetBalanceAsync());
        Assert.Equal(HttpStatusCode.OK, empty2xxEx.StatusCode);

        var badJsonEx = await Assert.ThrowsAsync<CisPayApiException>(() => client.Payments.GetBalanceAsync());
        Assert.Equal(HttpStatusCode.OK, badJsonEx.StatusCode);

        var rawEx = await Assert.ThrowsAsync<CisPayApiException>(() => client.WhiteLabel.GetCardDirectBundleAsync());
        Assert.Equal(HttpStatusCode.Forbidden, rawEx.StatusCode);
        Assert.Equal("Bundle disabled", rawEx.Detail);
    }

    [Fact]
    public void OptionsValidator_ValidatesAllConstraints()
    {
        var validator = new CisPayOptionsValidator();

        Assert.True(validator.Validate(null, TestFactory.CreateOptions()).Succeeded);
        Assert.True(validator.Validate(null, null!).Failed);

        var invalidBaseUrl = TestFactory.CreateOptions();
        invalidBaseUrl.BaseUrl = new Uri("ftp://api.cispay.app");
        Assert.True(validator.Validate(null, invalidBaseUrl).Failed);

        var emptyShop = TestFactory.CreateOptions();
        emptyShop.ShopId = Guid.Empty;
        Assert.True(validator.Validate(null, emptyShop).Failed);

        var emptyKey = TestFactory.CreateOptions();
        emptyKey.ApiKey = "   ";
        Assert.True(validator.Validate(null, emptyKey).Failed);

        var badTimeout = TestFactory.CreateOptions();
        badTimeout.Timeout = TimeSpan.Zero;
        Assert.True(validator.Validate(null, badTimeout).Failed);

        Assert.Throws<ArgumentNullException>(() => CisPayOptionsValidator.ValidateOrThrow(null!));
        Assert.Throws<ArgumentException>(() => CisPayOptionsValidator.ValidateOrThrow(badTimeout));
    }
}

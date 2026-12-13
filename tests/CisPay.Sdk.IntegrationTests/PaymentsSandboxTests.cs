using System.Net;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Payments;
using Xunit;

namespace CisPay.Sdk.IntegrationTests;

public sealed class PaymentsSandboxTests : IClassFixture<SandboxFixture>
{
    private readonly SandboxFixture _fixture;

    public PaymentsSandboxTests(SandboxFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetStoreCapabilitiesAndBalanceAndLists_Succeed()
    {
        using var client = _fixture.CreateClient();

        var capabilities = await client.Payments.GetStoreCapabilitiesAsync();
        Assert.Equal(_fixture.ShopId, capabilities.StoreId);
        Assert.False(string.IsNullOrWhiteSpace(capabilities.StoreName));
        Assert.NotEmpty(capabilities.PaymentMethods);

        var balance = await client.Payments.GetBalanceAsync();
        Assert.NotNull(balance);

        var transactions = await client.Payments.ListTransactionsAsync(new TransactionListQuery
        {
            Limit = 5,
            Offset = 0
        });
        Assert.NotNull(transactions);
        Assert.NotNull(transactions.Items);

        var conversions = await client.Payments.ListConversionsAsync(new ConversionListQuery
        {
            Limit = 5,
            Offset = 0
        });
        Assert.NotNull(conversions);
        Assert.NotNull(conversions.Items);
    }

    [Fact]
    public async Task CreatePayment_QueryByIdAndOrderId_AndDuplicateOrderIdReturns400()
    {
        using var client = _fixture.CreateClient();

        var capabilities = await client.Payments.GetStoreCapabilitiesAsync();
        var activeMethod = capabilities.PaymentMethods
            .Where(m => m.IsActive)
            .OrderByDescending(m => m.PaymentMethod == PaymentMethod.Sbp)
            .Select(m => (PaymentMethod?)m.PaymentMethod)
            .FirstOrDefault();

        var orderId = SandboxFixture.UniqueOrderId();
        var created = await client.Payments.CreatePaymentAsync(new PaymentCreateRequest
        {
            Amount = 10000,
            Currency = "RUB",
            OrderId = orderId,
            PaymentMethod = activeMethod,
            Description = "cisPAY SDK integration test",
            Payload = "sdk-it"
        });

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(orderId, created.OrderId);
        Assert.Equal(10000, created.Amount);
        Assert.Equal(PublicTransactionStatus.Pending, created.Status);

        var byId = await client.Payments.GetPaymentStatusByIdAsync(created.Id);
        Assert.Equal(created.Id, byId.Id);
        Assert.Equal(orderId, byId.OrderId);

        var byOrderId = await client.Payments.GetPaymentStatusByOrderIdAsync(orderId);
        Assert.Equal(created.Id, byOrderId.Id);
        Assert.Equal(orderId, byOrderId.OrderId);

        var dupEx = await Assert.ThrowsAsync<CisPayApiException>(() =>
            client.Payments.CreatePaymentAsync(new PaymentCreateRequest
            {
                Amount = 10000,
                Currency = "RUB",
                OrderId = orderId,
                PaymentMethod = activeMethod
            }));
        Assert.Equal(HttpStatusCode.BadRequest, dupEx.StatusCode);
    }

    [Fact]
    public async Task MissingPaymentReturns404_AndInvalidCredentialsReturn401()
    {
        using var client = _fixture.CreateClient();
        var notFoundEx = await Assert.ThrowsAsync<CisPayApiException>(() =>
            client.Payments.GetPaymentStatusByIdAsync(Guid.NewGuid()));
        Assert.Equal(HttpStatusCode.NotFound, notFoundEx.StatusCode);

        using var badClient = _fixture.CreateInvalidAuthClient();
        var unauthEx = await Assert.ThrowsAsync<CisPayApiException>(() =>
            badClient.Payments.GetBalanceAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthEx.StatusCode);
    }
}

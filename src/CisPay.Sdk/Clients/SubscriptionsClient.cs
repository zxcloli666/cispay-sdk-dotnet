using System.Globalization;
using CisPay.Sdk.Compatibility;
using CisPay.Sdk.Models.Common;
using CisPay.Sdk.Models.Subscriptions;
using CisPay.Sdk.Transport;

namespace CisPay.Sdk.Clients;

public sealed class SubscriptionsClient : ISubscriptionsClient
{
    private readonly ICisPayTransport _transport;

    public SubscriptionsClient(ICisPayTransport transport)
    {
        Guard.NotNull(transport);
        _transport = transport;
    }

    public Task<SubscriptionResponse> CreateSubscriptionAsync(
        SubscriptionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNull(request);
        return _transport.PostAsync<SubscriptionCreateRequest, SubscriptionResponse>(
            "subscriptions",
            request,
            cancellationToken);
    }

    public Task<SubscriptionListResponse> ListSubscriptionsAsync(
        SubscriptionListQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var path = BuildListPath(query);
        return _transport.GetAsync<SubscriptionListResponse>(path, cancellationToken);
    }

    public Task<SubscriptionDetailResponse> GetSubscriptionAsync(
        Guid subscriptionId,
        CancellationToken cancellationToken = default)
    {
        ValidateSubscriptionId(subscriptionId);
        return _transport.GetAsync<SubscriptionDetailResponse>(
            $"subscriptions/{subscriptionId:D}",
            cancellationToken);
    }

    public Task<SubscriptionResponse> UpdateSubscriptionAsync(
        Guid subscriptionId,
        SubscriptionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateSubscriptionId(subscriptionId);
        Guard.NotNull(request);
        return _transport.PatchAsync<SubscriptionUpdateRequest, SubscriptionResponse>(
            $"subscriptions/{subscriptionId:D}",
            request,
            cancellationToken);
    }

    public Task<SubscriptionResponse> CancelSubscriptionAsync(
        Guid subscriptionId,
        CancellationToken cancellationToken = default)
    {
        ValidateSubscriptionId(subscriptionId);
        return _transport.PostAsync<SubscriptionResponse>(
            $"subscriptions/{subscriptionId:D}/cancel",
            cancellationToken);
    }

    private static void ValidateSubscriptionId(Guid subscriptionId)
    {
        if (subscriptionId == Guid.Empty)
        {
            throw new ArgumentException("Subscription ID cannot be empty.", nameof(subscriptionId));
        }
    }

    private static string BuildListPath(SubscriptionListQuery? query)
    {
        if (query is null)
        {
            return "subscriptions";
        }

        var parameters = new List<string>(3);

        if (query.Limit.HasValue)
        {
            var limit = query.Limit.Value.ToString(CultureInfo.InvariantCulture);
            parameters.Add($"limit={Uri.EscapeDataString(limit)}");
        }

        if (query.Offset.HasValue)
        {
            var offset = query.Offset.Value.ToString(CultureInfo.InvariantCulture);
            parameters.Add($"offset={Uri.EscapeDataString(offset)}");
        }

        if (query.Status.HasValue)
        {
            var status = MapSubscriptionStatus(query.Status.Value);
            parameters.Add($"status={Uri.EscapeDataString(status)}");
        }

        return parameters.Count == 0
            ? "subscriptions"
            : $"subscriptions?{string.Join("&", parameters)}";
    }

    private static string MapSubscriptionStatus(SubscriptionStatus status)
    {
        return status switch
        {
            SubscriptionStatus.Pending => "PENDING",
            SubscriptionStatus.Active => "ACTIVE",
            SubscriptionStatus.Paused => "PAUSED",
            SubscriptionStatus.Cancelled => "CANCELLED",
            SubscriptionStatus.Failed => "FAILED",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unsupported subscription status.")
        };
    }
}

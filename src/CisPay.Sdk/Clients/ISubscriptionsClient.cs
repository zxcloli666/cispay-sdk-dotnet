using CisPay.Sdk.Models.Subscriptions;

namespace CisPay.Sdk.Clients;

public interface ISubscriptionsClient
{
    Task<SubscriptionResponse> CreateSubscriptionAsync(
        SubscriptionCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<SubscriptionListResponse> ListSubscriptionsAsync(
        SubscriptionListQuery? query = null,
        CancellationToken cancellationToken = default);

    Task<SubscriptionDetailResponse> GetSubscriptionAsync(
        Guid subscriptionId,
        CancellationToken cancellationToken = default);

    Task<SubscriptionResponse> UpdateSubscriptionAsync(
        Guid subscriptionId,
        SubscriptionUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<SubscriptionResponse> CancelSubscriptionAsync(
        Guid subscriptionId,
        CancellationToken cancellationToken = default);
}

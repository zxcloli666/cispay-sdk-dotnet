namespace CisPay.Sdk.Models.Webhooks;

public sealed record CisPayWebhookEvent(
    WebhookEventKind Kind,
    PaymentWebhookPayload? Payment,
    SubscriptionWebhookPayload? Subscription,
    string? HeaderEventName);

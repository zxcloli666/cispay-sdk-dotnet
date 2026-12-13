namespace CisPay.Sdk.Models.Webhooks;

public static class SubscriptionWebhookEvents
{
    public const string Activated = "subscription.activated";
    public const string Cancelled = "subscription.cancelled";
    public const string Failed = "subscription.failed";
}

public static class SubscriptionEndReasons
{
    public const string CancelledByMerchant = "cancelled_by_merchant";
    public const string CancelledByAdmin = "cancelled_by_admin";
    public const string UnboundInBank = "unbound_in_bank";
    public const string ChargesDeclined = "charges_declined";
    public const string FirstPaymentFailed = "first_payment_failed";
    public const string NotActivated = "not_activated";
}

public static class WebhookInitiators
{
    public const string Merchant = "merchant";
    public const string Admin = "admin";
    public const string CustomerBank = "customer_bank";
    public const string System = "system";
}

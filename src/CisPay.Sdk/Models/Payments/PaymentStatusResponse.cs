using System.Text.Json.Serialization;
using CisPay.Sdk.Models.Common;

namespace CisPay.Sdk.Models.Payments;

public sealed record PaymentStatusResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("order_id")]
    public string OrderId { get; init; } = string.Empty;

    [JsonPropertyName("status")]
    public PublicTransactionStatus Status { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }

    [JsonPropertyName("charged_amount")]
    public long ChargedAmount { get; init; }

    [JsonPropertyName("payment_method")]
    public PaymentMethod? PaymentMethod { get; init; }

    [JsonPropertyName("method_selection_required")]
    public bool MethodSelectionRequired { get; init; }

    [JsonPropertyName("selectable_methods")]
    public IReadOnlyList<SelectableMethod> SelectableMethods { get; init; } = [];

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "RUB";

    [JsonPropertyName("store_name")]
    public string StoreName { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("available_methods")]
    public IReadOnlyList<string> AvailableMethods { get; init; } = [];

    [JsonPropertyName("is_sandbox")]
    public bool IsSandbox { get; init; }

    [JsonPropertyName("block_reason")]
    public string? BlockReason { get; init; }

    [JsonPropertyName("is_subscription")]
    public bool IsSubscription { get; init; }

    [JsonPropertyName("subscription_interval_days")]
    public int? SubscriptionIntervalDays { get; init; }

    [JsonPropertyName("brand_primary_color")]
    public string? BrandPrimaryColor { get; init; }

    [JsonPropertyName("brand_gradient_end")]
    public string? BrandGradientEnd { get; init; }

    [JsonPropertyName("brand_logo_url")]
    public string? BrandLogoUrl { get; init; }

    [JsonPropertyName("checkout_template")]
    public string CheckoutTemplate { get; init; } = "simple";

    [JsonPropertyName("checkout_theme")]
    public string CheckoutTheme { get; init; } = "dark";

    [JsonPropertyName("sbp_qr_payload")]
    public string? SbpQrPayload { get; init; }

    [JsonPropertyName("sbp_retry_available")]
    public bool SbpRetryAvailable { get; init; }

    [JsonPropertyName("crypto_networks")]
    public IReadOnlyList<CryptoNetworkInfo> CryptoNetworks { get; init; } = [];

    [JsonPropertyName("crypto")]
    public CryptoInvoiceInfo? Crypto { get; init; }

    [JsonPropertyName("payment_in_progress")]
    public bool PaymentInProgress { get; init; }

    [JsonPropertyName("redirect_success_url")]
    public string? RedirectSuccessUrl { get; init; }

    [JsonPropertyName("redirect_fail_url")]
    public string? RedirectFailUrl { get; init; }

    [JsonPropertyName("paid_at")]
    public DateTimeOffset? PaidAt { get; init; }

    [JsonPropertyName("payload")]
    public string? Payload { get; init; }

    [JsonPropertyName("source_currency")]
    public string? SourceCurrency { get; init; }

    [JsonPropertyName("source_amount")]
    public long? SourceAmount { get; init; }

    [JsonPropertyName("fx_rate")]
    public decimal? FxRate { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("link_opened_at")]
    public DateTimeOffset? LinkOpenedAt { get; init; }

    [JsonPropertyName("link_pre_visit_expiry_minutes")]
    public int LinkPreVisitExpiryMinutes { get; init; } = 30;

    [JsonPropertyName("link_post_visit_expiry_minutes")]
    public int LinkPostVisitExpiryMinutes { get; init; } = 30;

    [JsonPropertyName("expires_in_seconds")]
    public int ExpiresInSeconds { get; init; }
}

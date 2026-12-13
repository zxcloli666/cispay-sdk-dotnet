using System.Text.Json.Serialization;

namespace CisPay.Sdk.Models.Exchange;

public sealed record ExchangePaymentCreateRequest
{
    [JsonPropertyName("customer_ip")]
    public required string CustomerIp { get; init; }

    [JsonPropertyName("customer_user_agent")]
    public required string CustomerUserAgent { get; init; }

    [JsonPropertyName("customer_phone_or_card")]
    public required string CustomerPhoneOrCard { get; init; }

    [JsonPropertyName("customer_bank_code")]
    public required string CustomerBankCode { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("customer_email")]
    public required string CustomerEmail { get; init; }

    [JsonPropertyName("receive_address")]
    public required string ReceiveAddress { get; init; }

    [JsonPropertyName("receive_currency")]
    public required string ReceiveCurrency { get; init; }

    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "RUB";

    [JsonPropertyName("customer_last_name")]
    public string? CustomerLastName { get; init; }

    [JsonPropertyName("customer_first_name")]
    public string? CustomerFirstName { get; init; }

    [JsonPropertyName("customer_middle_name")]
    public string? CustomerMiddleName { get; init; }

    [JsonPropertyName("customer_birth_date")]
    public string? CustomerBirthDate { get; init; }

    [JsonPropertyName("customer_passport")]
    public string? CustomerPassport { get; init; }

    [JsonPropertyName("customer_passport_issue_date")]
    public string? CustomerPassportIssueDate { get; init; }

    [JsonPropertyName("customer_inn")]
    public string? CustomerInn { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("payload")]
    public string? Payload { get; init; }

    [JsonPropertyName("redirect_success_url")]
    public string? RedirectSuccessUrl { get; init; }

    [JsonPropertyName("redirect_fail_url")]
    public string? RedirectFailUrl { get; init; }
}

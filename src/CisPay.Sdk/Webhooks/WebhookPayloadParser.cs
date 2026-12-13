using System.Text;
using System.Text.Json;
using CisPay.Sdk.Exceptions;
using CisPay.Sdk.Models.Webhooks;
using CisPay.Sdk.Serialization;

namespace CisPay.Sdk.Webhooks;

public sealed class WebhookPayloadParser : IWebhookParser
{
    public CisPayWebhookEvent Parse(ReadOnlySpan<byte> rawBody, string? eventHeader = null)
    {
        if (IsEmptyOrWhitespace(rawBody))
        {
            throw new CisPayWebhookException("Webhook payload cannot be empty.");
        }

        using var document = ParseJsonDocument(rawBody);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new CisPayWebhookException($"Webhook payload must be a JSON object, but got {root.ValueKind}.");
        }

        var normalizedHeaderEvent = string.IsNullOrWhiteSpace(eventHeader) ? null : eventHeader;

        if (TryGetPropertyIgnoreCase(root, "event", out var eventElement)
            && eventElement.ValueKind != JsonValueKind.Null)
        {
            return ParseSubscriptionEvent(root, eventElement, normalizedHeaderEvent);
        }

        if (TryGetPropertyIgnoreCase(root, "object", out var objectElement)
            && objectElement.ValueKind == JsonValueKind.String
            && string.Equals(objectElement.GetString(), "subscription", StringComparison.OrdinalIgnoreCase))
        {
            throw new CisPayWebhookException("Subscription webhook payload is missing a valid 'event' field.");
        }

        return ParsePaymentEvent(root, normalizedHeaderEvent);
    }

    public CisPayWebhookEvent Parse(string rawBody, string? eventHeader = null)
    {
        if (string.IsNullOrWhiteSpace(rawBody))
        {
            throw new CisPayWebhookException("Webhook payload cannot be empty.");
        }

        var bodyBytes = Encoding.UTF8.GetBytes(rawBody);
        return Parse(bodyBytes.AsSpan(), eventHeader);
    }

    private static CisPayWebhookEvent ParseSubscriptionEvent(
        JsonElement root,
        JsonElement eventElement,
        string? headerEvent)
    {
        if (eventElement.ValueKind != JsonValueKind.String)
        {
            throw new CisPayWebhookException("Webhook 'event' field must be a string.");
        }

        var bodyEvent = eventElement.GetString();
        if (string.IsNullOrWhiteSpace(bodyEvent))
        {
            throw new CisPayWebhookException("Webhook 'event' field cannot be empty.");
        }

        if (headerEvent is not null && !string.Equals(headerEvent, bodyEvent, StringComparison.Ordinal))
        {
            throw new CisPayWebhookException(
                $"Webhook X-CISPay-Event header '{headerEvent}' does not match payload event '{bodyEvent}'.");
        }

        ValidateSubscriptionFields(root);
        var payload = DeserializePayload<SubscriptionWebhookPayload>(root);
        return new CisPayWebhookEvent(WebhookEventKind.Subscription, null, payload, headerEvent);
    }

    private static CisPayWebhookEvent ParsePaymentEvent(JsonElement root, string? headerEvent)
    {
        ValidatePaymentFields(root);
        var payload = DeserializePayload<PaymentWebhookPayload>(root);
        return new CisPayWebhookEvent(WebhookEventKind.Payment, payload, null, headerEvent);
    }

    private static void ValidatePaymentFields(JsonElement root)
    {
        RequireString(root, "id");
        RequireString(root, "store_id");
        RequireString(root, "order_id");
        RequireString(root, "payment_method");
        RequireString(root, "status");
        RequireNumber(root, "amount");
        RequireString(root, "currency");
        RequireNumber(root, "charged_amount");
        RequireNumber(root, "merchant_revenue");
        RequireBoolean(root, "is_sandbox");
        RequireString(root, "timestamp");
    }

    private static void ValidateSubscriptionFields(JsonElement root)
    {
        RequireString(root, "event");
        RequireString(root, "object");
        RequireString(root, "id");
        RequireString(root, "store_id");
        RequireString(root, "customer_id");
        RequireString(root, "payment_method");
        RequireString(root, "status");
        RequireNumber(root, "amount");
        RequireString(root, "currency");
        RequireNumber(root, "interval_days");
        RequireString(root, "subscription_purpose");
        RequireString(root, "occurred_at");
        RequireString(root, "timestamp");
    }

    private static JsonDocument ParseJsonDocument(ReadOnlySpan<byte> rawBody)
    {
        try
        {
            return JsonDocument.Parse(rawBody.ToArray());
        }
        catch (JsonException ex)
        {
            throw new CisPayWebhookException("Webhook payload contains invalid JSON.", ex);
        }
    }

    private static TPayload DeserializePayload<TPayload>(JsonElement root)
    {
        try
        {
            var payload = root.Deserialize<TPayload>(CisPayJsonOptions.Default);
            return payload ?? throw new CisPayWebhookException("Webhook payload deserialized to null.");
        }
        catch (JsonException ex)
        {
            throw new CisPayWebhookException("Failed to deserialize webhook payload.", ex);
        }
    }

    private static void RequireString(JsonElement root, string fieldName)
    {
        if (!TryGetPropertyIgnoreCase(root, fieldName, out var element)
            || element.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(element.GetString()))
        {
            throw new CisPayWebhookException($"Webhook payload is missing required string field '{fieldName}'.");
        }
    }

    private static void RequireNumber(JsonElement root, string fieldName)
    {
        if (!TryGetPropertyIgnoreCase(root, fieldName, out var element)
            || element.ValueKind != JsonValueKind.Number)
        {
            throw new CisPayWebhookException($"Webhook payload is missing required numeric field '{fieldName}'.");
        }
    }

    private static void RequireBoolean(JsonElement root, string fieldName)
    {
        if (!TryGetPropertyIgnoreCase(root, fieldName, out var element)
            || (element.ValueKind != JsonValueKind.True && element.ValueKind != JsonValueKind.False))
        {
            throw new CisPayWebhookException($"Webhook payload is missing required boolean field '{fieldName}'.");
        }
    }

    private static bool TryGetPropertyIgnoreCase(JsonElement obj, string name, out JsonElement value)
    {
        if (obj.TryGetProperty(name, out value))
        {
            return true;
        }

        foreach (var property in obj.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static bool IsEmptyOrWhitespace(ReadOnlySpan<byte> bytes)
    {
        foreach (var b in bytes)
        {
            if (b is not (byte)' ' and not (byte)'\t' and not (byte)'\r' and not (byte)'\n')
            {
                return false;
            }
        }

        return true;
    }
}

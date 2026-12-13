using System.Net;
using System.Text.Json;
using CisPay.Sdk.Exceptions;

namespace CisPay.Sdk.Transport;

public static class ApiErrorParser
{
    private const HttpStatusCode UnprocessableEntityStatusCode = (HttpStatusCode)422;
    public static CisPayApiException Parse(HttpStatusCode statusCode, string? responseBody)
    {
        if (responseBody is null || string.IsNullOrWhiteSpace(responseBody))
        {
            return CreateGenericException(statusCode, responseBody);
        }

        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("detail", out var detailElement))
            {
                if (detailElement.ValueKind == JsonValueKind.Array)
                {
                    return CreateValidationException(detailElement, statusCode, responseBody);
                }

                if (detailElement.ValueKind == JsonValueKind.String)
                {
                    var detail = detailElement.GetString();
                    var message = string.IsNullOrWhiteSpace(detail)
                        ? FormatStatusMessage(statusCode)
                        : $"cisPAY API error {(int)statusCode}: {detail}";
                    return new CisPayApiException(statusCode, message, detail, responseBody);
                }
            }

            if (statusCode == UnprocessableEntityStatusCode && root.ValueKind == JsonValueKind.Array)
            {
                return CreateValidationException(root, statusCode, responseBody);
            }
        }
        catch (JsonException)
        {
        }

        return CreateGenericException(statusCode, responseBody);
    }

    private static CisPayApiException CreateValidationException(
        JsonElement arrayElement,
        HttpStatusCode statusCode,
        string responseBody)
    {
        var items = new List<ValidationErrorItem>();
        foreach (var entry in arrayElement.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var location = ParseLocation(entry);
            var msg = entry.TryGetProperty("msg", out var msgEl) && msgEl.ValueKind == JsonValueKind.String
                ? msgEl.GetString() ?? string.Empty
                : string.Empty;
            var type = entry.TryGetProperty("type", out var typeEl) && typeEl.ValueKind == JsonValueKind.String
                ? typeEl.GetString() ?? string.Empty
                : string.Empty;

            items.Add(new ValidationErrorItem(location, msg, type));
        }

        var message = items.Count > 0
            ? $"cisPAY API validation error ({(int)statusCode}): {string.Join("; ", items.Select(i => i.Message))}"
            : $"cisPAY API validation error ({(int)statusCode}).";

        return new CisPayValidationException(message, items, responseBody);
    }

    private static IReadOnlyList<string> ParseLocation(JsonElement entry)
    {
        if (!entry.TryGetProperty("loc", out var locElement) || locElement.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        var location = new List<string>();
        foreach (var segment in locElement.EnumerateArray())
        {
            location.Add(segment.ValueKind == JsonValueKind.String
                ? segment.GetString() ?? string.Empty
                : segment.ToString());
        }

        return location;
    }

    private static CisPayApiException CreateGenericException(HttpStatusCode statusCode, string? responseBody)
    {
        return new CisPayApiException(statusCode, FormatStatusMessage(statusCode), null, responseBody);
    }

    private static string FormatStatusMessage(HttpStatusCode statusCode)
    {
        return $"cisPAY API request failed with status code {(int)statusCode} ({statusCode}).";
    }
}

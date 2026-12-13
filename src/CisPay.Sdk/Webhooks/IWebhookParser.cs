using CisPay.Sdk.Models.Webhooks;

namespace CisPay.Sdk.Webhooks;

public interface IWebhookParser
{
    CisPayWebhookEvent Parse(ReadOnlySpan<byte> rawBody, string? eventHeader = null);

    CisPayWebhookEvent Parse(string rawBody, string? eventHeader = null);
}

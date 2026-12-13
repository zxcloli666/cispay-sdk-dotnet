using CisPay.Sdk.Models.Webhooks;

namespace CisPay.Sdk.Webhooks;

public interface IWebhookHandler : IWebhookSignatureVerifier, IWebhookParser
{
    CisPayWebhookEvent VerifyAndParse(
        ReadOnlySpan<byte> rawBody,
        string? signatureHeader,
        string? eventHeader = null);

    CisPayWebhookEvent VerifyAndParse(
        string rawBody,
        string? signatureHeader,
        string? eventHeader = null);
}
